# 老版 AKStream 停流误锁回归与恢复

2026-11-12，目标为老版 AKStream 的 `dev`，基线提交 `f6da966`。本次源码修复没有部署到现场，也没有修改 AKStream.Next 或 ZLMediaKit。

## 修复与证据

| 证据 | 发现 | 修复 |
|---|---|---|
| 隔离复现中 BYE 已成功、接收服务已不存在，仍报“无法查询当前接收服务” | 旧版 ZLM 的成功空结果可为 `{"code":0}`，原代码把缺少 data 当查询失败 | 只对明确 code=0 的合法空结果归一化，兼容 data 缺失、null 和空数组 |
| 反复停止后前端收到多次重复的“本地关闭失败” | 原任务不断追加历史错误文本 | 每次清理只保存本次原因，区分查询前/关闭后查询及 Keeper 保存失败 |
| 原 BYE 得到 481，却仍被判成等待超时 | 原应答处理只接受 200 | 仅对匹配 Call-ID、BYE 方法及当前 CSeq 的 481 确认原 dialog 不存在；错误方法及旧序号仍拒绝 |
| 两台模拟设备并发反复停流、换新端口重开 | 需要验证最后一路停止后列表变空、以及旧端口仍在冷却时能选新端口 | 使用真实 WebApiHelper、SIP 应答处理、Keeper 状态与端口分配器，验证三轮并发停止/重新打开接收服务 |

旧版格式依据：[ZLM listRtpServer 实现](https://github.com/ZLMediaKit/ZLMediaKit/blob/a12b7c8/server/WebApi.cpp#L1088-L1097)。BYE 481 依据：[RFC 3261 第 15.1 节](https://www.rfc-editor.org/rfc/rfc3261.html#section-15.1)。现场是否命中空结果问题，还需以实际 listRtpServer 返回和 `BYE/RTP关闭/保存` 日志核对。

## 现场恢复顺序

1. 暂停客户端反复调用 StreamLive/StreamStop，保留日志和 Keeper 配置目录中的 RtpPortStops.json。
2. 使用与 f6da966 配套部署匹配的新 AKStreamWeb 构建及共享库；本次生产代码涉及 AKStreamWeb.dll、LibZLMediaKitMediaServer.dll、LibGB28181SipServer.dll。先备份原程序，停止 Web 进程后整体替换这三个程序集，再按原方式启动。保留原配置、数据库、ZLM 和 Keeper 隔离状态。
3. 对每台受影响设备分别调用一次现有 StreamStop，继续原隔离任务。自动尝试达到上限的历史任务不会只因更新程序就再次执行，显式停止可以触发恢复。
4. 确认停止成功，或日志显示对应端口 `BYE:True -> RTP关闭:True -> 保存:True` 后，再调用 StreamLive。旧端口继续按现场 RtpPortCdTime 冷却，正常分配器可选择其他空闲端口，不必等旧端口冷却到期。
5. 先单设备恢复，再运行双设备测试；记录两台设备的 mainId、每次接收端口和上述清理结果。

若更新后仍失败，新错误会区分 ZLM 查询/响应问题与设备 BYE 未确认。真正无应答、鉴权失败、无法确认本地关闭时仍保留隔离；不能通过删除状态文件或减小 CdTime 把未知状态当成功。本补丁没有直接取消按通道检查待清理任务的门槛，之前讨论的“本地关闭确认后允许 BYE 未确认的会话换端口重邀”尚未实施，需要另行验证旧回调及设备并发会话行为。

StreamStop 是停止设备到平台的共享源流，不是单个客户端退出播放。若两个客户端共享同一通道，关闭其中一个播放器时不应无条件调用 StreamStop，否则另一个客户端也会断流。仅停止本地播放器与全局停止源流应按实际业务区分。

## 验证入口与结果

```bash
dotnet run --project Tests/RtpStopRegression/RtpStopRegression.csproj -c Release --no-restore
dotnet run --project Tests/RecordingCleanupRegression/RecordingCleanupRegression.csproj --no-restore
```

- 停流回归 102 项通过，包含空结果三种格式、错误/损坏响应不能解除隔离、BYE 超时、200/481、错误方法及旧 CSeq、重启后的隔离、旧任务不能关闭新端口、双设备三轮并发换端口。
- 原录像清理回归 30 项通过，坏盘保留索引/录像的保护未修改。
- Release Web 及相关库构建无错误；历史 XML 文档/可空性警告未在本次扩散修改。
- 所有测试使用临时目录及回环 HTTP/SIP；没有连接实际设备、现场 MySQL 或正式 ZLM，双客户端测试不代表已完成现场浏览器验收。
- 所有本次修改的手写源码均少于 3000 行，Git 空白检查通过。

本机日志：`/Users/chatop/Downloads/log/analysis/legacy-empty-list-fix-release-tests.log`、`legacy-empty-list-fix-recording-regression.log`、`legacy-empty-list-fix-release-build.log`。复现和最终源输入摘要保存在同一 analysis 目录，本次不自动提交、推送或重启现场服务。
