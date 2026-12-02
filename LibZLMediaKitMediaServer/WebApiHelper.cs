using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibCommon;
using LibZLMediaKitMediaServer.Structs.WebRequest.ZLMediaKit;
using LibZLMediaKitMediaServer.Structs.WebResponse.ZLMediaKit;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LibZLMediaKitMediaServer
{
    public class WebApiHelper
    {
        private string _baseUri = "/index/api/";
        private int _httpClientTimeout;
        private string _ipAddress;
        private string _secret;
        private bool _useSSL = false;
        private ushort _webApiPort;


        public WebApiHelper(string ipAddress, ushort webApiPort, string secret, int httpClientTimeoutSec = 5,
            string baseUri = "",
            bool useSSL = false)
        {
            _webApiPort = webApiPort;
            _secret = secret;
            _ipAddress = ipAddress.Trim();
            _httpClientTimeout = httpClientTimeoutSec * 1000;
            if (!string.IsNullOrEmpty(baseUri))
            {
                _baseUri = baseUri;
            }

            _useSSL = useSSL;
        }

        /// <summary>
        /// 获取各epoll(或select)线程负载以及延时
        /// </summary>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitGetThreadsLoad GetThreadsLoad(out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}getThreadsLoad?secret={_secret}";
            try
            {
                var httpRet = NetHelper.HttpGetRequest(url, null, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZlMediaKitGetThreadsLoad = JsonHelper.FromJson<ResZLMediaKitGetThreadsLoad>(httpRet);
                    if (resZlMediaKitGetThreadsLoad != null)
                    {
                        return resZlMediaKitGetThreadsLoad;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 获取各后台epoll(或select)线程负载以及延时
        /// </summary>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitGetThreadsLoad GetWorkThreadsLoad(out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}getWorkThreadsLoad?secret={_secret}";
            try
            {
                var httpRet = NetHelper.HttpGetRequest(url, null, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZlMediaKitGetThreadsLoad = JsonHelper.FromJson<ResZLMediaKitGetThreadsLoad>(httpRet);
                    if (resZlMediaKitGetThreadsLoad != null)
                    {
                        return resZlMediaKitGetThreadsLoad;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 获取服务器配置
        /// </summary>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitConfig GetServerConfig(out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}getServerConfig";
            try
            {
                var req = new ReqZLMediaKitGetSystemConfig();
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZlMediaKitConfig = JsonHelper.FromJson<ResZLMediaKitConfig>(httpRet);
                    if (resZlMediaKitConfig != null)
                    {
                        return resZlMediaKitConfig;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 重启流媒体服务器（弃用）
        /// </summary>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitRestartServer RestartServer(out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}restartServer";
            try
            {
                var req = new ReqZLMediaKitRequestBase();
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitRestartServer = JsonHelper.FromJson<ResZLMediaKitRestartServer>(httpRet);
                    if (resZLMediaKitRestartServer != null)
                    {
                        return resZLMediaKitRestartServer;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 获取ZLMediakit的流列表
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitMediaList GetMediaList(ReqZLMediaKitGetMediaList req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}getMediaList";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitMediaList = JsonHelper.FromJson<ResZLMediaKitMediaList>(httpRet);
                    if (resZLMediaKitMediaList != null)
                    {
                        return resZLMediaKitMediaList;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 请求关闭流
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitCloseStreams CloseStreams(ReqZLMediaKitCloseStreams req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };


            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}close_streams";

            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitCloseStreams = JsonHelper.FromJson<ResZLMediaKitCloseStreams>(httpRet);
                    if (resZLMediaKitCloseStreams != null)
                    {
                        return resZLMediaKitCloseStreams;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>
        /// 获取所有TcpSession列表(获取所有tcp客户端相关信息)
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitGetAllSession GetAllSession(ReqZLMediaKitGetAllSession req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}getAllSession";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitGetAllSession = JsonHelper.FromJson<ResZLMediaKitGetAllSession>(httpRet);
                    if (resZLMediaKitGetAllSession != null)
                    {
                        return resZLMediaKitGetAllSession;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 断开tcp连接，比如说可以断开rtsp、rtmp播放器等
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitKickSession KickSession(ReqZLMediaKitGetAllSession req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}kick_session";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMeidakitKickSession = JsonHelper.FromJson<ResZLMediaKitKickSession>(httpRet);
                    if (resZLMeidakitKickSession != null)
                    {
                        return resZLMeidakitKickSession;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>
        /// 断开tcp连接，比如说可以断开rtsp、rtmp播放器等(多个)
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitKickSessions KickSessions(ReqZLMediaKitKickSessions req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}kick_sessions";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitKickSessions = JsonHelper.FromJson<ResZLMediaKitKickSessions>(httpRet);
                    if (resZLMediaKitKickSessions != null)
                    {
                        return resZLMediaKitKickSessions;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 添加流代理
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitAddStreamProxy AddStreamProxy(ReqZLMediaKitAddStreamProxy req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}addStreamProxy";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var timeoutSec = req.Timeout_Sec.HasValue && req.Timeout_Sec.Value > 0
                    ? (int)Math.Ceiling(req.Timeout_Sec.Value) + 5
                    : 15;

                var httpTimeout = Math.Max(_httpClientTimeout, timeoutSec * 1000);

                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", httpTimeout);
                
               // var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    //当发现有流已存在时断掉这个流
                    if (httpRet.ToLower().Contains("-1") && httpRet.ToLower().Contains("this") &&
                        httpRet.ToLower().Contains("stream") &&
                        httpRet.ToLower().Contains("already") && httpRet.ToLower().Contains("exists"))
                    {
                        var req2 = new ReqZLMediaKitCloseStreams()
                        {
                            App = req.App,
                            Force = true,
                            Stream = req.Stream,
                            Vhost = req.Vhost,
                        };
                        try
                        {
                            CloseStreams(req2, out _);
                        }
                        catch
                        {
                        }

                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.MediaServer_WebApiDataExcept,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                            ExceptMessage = httpRet,
                            ExceptStackTrace = JsonHelper.ToJson(httpRet + "\r\n" +
                                                                 "此处处理了AddStreamProxy返回This stream already exists的问题，先断开这个流，等后续拉流时应该能正常拉到"),
                        };
                        return null;
                    }

                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitAddStreamProxy = JsonHelper.FromJson<ResZLMediaKitAddStreamProxy>(httpRet);
                    if (resZLMediaKitAddStreamProxy != null)
                    {
                        return resZLMediaKitAddStreamProxy;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 添加ffmpeg流代理
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitAddFFmpegProxy AddFFmpegSource(ReqZLMediaKitAddFFmpegProxy req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}addFFmpegSource";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout * 12);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitAddFFmpegProxy = JsonHelper.FromJson<ResZLMediaKitAddFFmpegProxy>(httpRet);
                    if (resZLMediaKitAddFFmpegProxy != null)
                    {
                        return resZLMediaKitAddFFmpegProxy;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>
        /// 删除StreamProxy
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMeidaKitDelStreamProxy DelStreamProxy(ReqZLMediaKitDelStreamProxy req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}delStreamProxy";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout * 12);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMeidaKitDelStreamProxy = JsonHelper.FromJson<ResZLMeidaKitDelStreamProxy>(httpRet);
                    if (resZLMeidaKitDelStreamProxy != null)
                    {
                        return resZLMeidaKitDelStreamProxy;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 用于删除FFmpegSource
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMeidaKitDelFfMpegSource DelFFmpegSource(ReqZLMediaKitDelFFmpegSource req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}delFFmpegSource";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout * 12);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMeidaKitDelFfMpegSource = JsonHelper.FromJson<ResZLMeidaKitDelFfMpegSource>(httpRet);
                    if (resZLMeidaKitDelFfMpegSource != null)
                    {
                        return resZLMeidaKitDelFfMpegSource;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>
        /// 获取rtp代理时的某路ssrc rtp信息
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitGetRtpInfo GetRtpInfo(ReqZLMediaKitGetRtpInfo req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}getRtpInfo";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitGetRtpInfo = JsonHelper.FromJson<ResZLMediaKitGetRtpInfo>(httpRet);
                    if (resZLMediaKitGetRtpInfo != null)
                    {
                        return resZLMediaKitGetRtpInfo;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 开始录制
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitStartRecord StartRecord(ReqZLMediaKitStartRecord req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}startRecord";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                GCommon.Logger.Debug(
                    $"[{Common.LoggerHead}]->请求录制接口->{reqData}");

                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitStartRecord = JsonHelper.FromJson<ResZLMediaKitStartRecord>(httpRet);
                    if (resZLMediaKitStartRecord != null)
                    {
                        return resZLMediaKitStartRecord;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 停止录制
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitStopRecord StopRecord(ReqZLMediaKitStopRecord req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}stopRecord";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitStopRecord = JsonHelper.FromJson<ResZLMediaKitStopRecord>(httpRet);
                    if (resZLMediaKitStopRecord != null)
                    {
                        return resZLMediaKitStopRecord;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 流是否正在录制
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitIsRecording IsRecording(ReqZLMediaKitIsRecording req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}isRecording";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitIsRecording = JsonHelper.FromJson<ResZLMediaKitIsRecording>(httpRet);
                    if (resZLMediaKitIsRecording != null)
                    {
                        return resZLMediaKitIsRecording;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>
        /// 获取流截图
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public string GetSnap(ReqZLMediaKitGetSnap req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };
            req.Url = req.Url.Replace(_ipAddress, "127.0.0.1");
            string url = (_useSSL ? "https://" : "http://") +
                         $"{_ipAddress}:{_webApiPort}{_baseUri}getSnap?secret={this._secret}&url={req.Url}&timeout_sec={req.Timeout_Sec}&expire_sec={req.Expire_Sec}";

            try
            {
                string base64 = "";
                var httpRet = NetHelper.DownloadFileToBase64(url, out base64);
                if (httpRet && !string.IsNullOrEmpty(base64))
                {
                    return base64;
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 创建rtp服务
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitOpenRtpPort OpenRtpPort(ReqZLMediaKitOpenRtpPort req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}openRtpServer";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitOpenRtpPort = JsonHelper.FromJson<ResZLMediaKitOpenRtpPort>(httpRet);
                    if (resZLMediaKitOpenRtpPort != null)
                    {
                        return resZLMediaKitOpenRtpPort;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 关闭rtp服务
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitCloseRtpPort CloseRtpPort(ReqZLMediaKitCloseRtpPort req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}closeRtpServer";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitCloseRtpPort = JsonHelper.FromJson<ResZLMediaKitCloseRtpPort>(httpRet);
                    if (resZLMediaKitCloseRtpPort != null)
                    {
                        return resZLMediaKitCloseRtpPort;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }


        /// <summary>
        /// 获取 RTP 接收服务列表。明确成功但省略 data、data=null 或空数组均表示没有接收服务；
        /// 错误响应、缺少明确状态码或损坏列表不能作为端口已关闭的依据。
        /// </summary>
        /// <param name="req">接收服务列表请求，密钥由当前媒体服务器配置自动填入。</param>
        /// <param name="rs">网络或解析错误；业务错误还需检查返回对象的 Code。</param>
        /// <returns>明确成功时 Data 为非空引用的集合；集合可以为空。网络或格式异常返回 null。</returns>
        public ResZLMediaKitListRtpServer ListRtpServer(ReqZLMediaKitRequestBase req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}listRtpServer";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitListRtpServer = ParseRtpServerList(httpRet);
                    if (resZLMediaKitListRtpServer != null)
                    {
                        return resZLMediaKitListRtpServer;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>解析同一次 API 的原始结果，只把明确 code=0 的合法空列表归一化为空集合。</summary>
        /// <param name="body">ZLM listRtpServer 返回的完整 JSON 正文，不包含请求密钥。</param>
        /// <returns>带明确业务状态码的接收服务列表；失败业务码仍由调用者检查。</returns>
        /// <exception cref="JsonException">状态码缺失、正文不完整或列表内容损坏时拒绝确认端口关闭。</exception>
        private static ResZLMediaKitListRtpServer ParseRtpServerList(string body)
        {
            using var reader = new JsonTextReader(new StringReader(body));
            var root = JObject.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
            if (reader.Read()) throw new JsonSerializationException("RTP 接收服务响应包含额外 JSON 内容。");
            var codes = root.Properties().Where(x => x.Name.Equals("code", StringComparison.OrdinalIgnoreCase)).ToArray();
            if (codes.Length != 1 || codes[0].Value.Type != JTokenType.Integer)
                throw new JsonSerializationException("RTP 接收服务响应缺少明确的整数 code。");
            var response = new ResZLMediaKitListRtpServer
            {
                Code = codes[0].Value.Value<int>(),
                Msg = root.GetValue("msg", StringComparison.OrdinalIgnoreCase)?.Value<string>()
            };
            if (response.Code != 0) return response;
            response.Data = new List<RtpPortData>();
            var fields = root.Properties().Where(x => x.Name.Equals("data", StringComparison.OrdinalIgnoreCase)).ToArray();
            if (fields.Length > 1) throw new JsonSerializationException("RTP 接收服务响应包含冲突的 data 字段。");
            if (fields.Length == 0 || fields[0].Value.Type == JTokenType.Null) return response;
            if (fields[0].Value.Type != JTokenType.Array)
                throw new JsonSerializationException("RTP 接收服务列表不是数组。");
            response.Data = fields[0].Value.ToObject<List<RtpPortData>>();
            if (response.Data == null || response.Data.Any(x => x == null || x.Port == null || x.Port == 0 || string.IsNullOrWhiteSpace(x.Stream_Id)))
                throw new JsonSerializationException("RTP 接收服务列表含有无效端口或流标识。");
            return response;
        }

        /// <summary>
        /// 向上级发送rtp数据
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediakitStartSendRtp StartSendRtp(ReqZLMediaKitStartSendRtp req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}startSendRtp";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediakitStartSendRtp = JsonHelper.FromJson<ResZLMediakitStartSendRtp>(httpRet);
                    if (resZLMediakitStartSendRtp != null)
                    {
                        return resZLMediakitStartSendRtp;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }

        /// <summary>
        /// 结束向上级发送rtp数据
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rs"></param>
        /// <returns></returns>
        public ResZLMediaKitResponseBase StopSendRtp(ReqZLMediaKitStopSendRtp req, out ResponseStruct rs)
        {
            rs = new ResponseStruct()
            {
                Code = ErrorNumber.None,
                Message = ErrorMessage.ErrorDic![ErrorNumber.None],
            };

            string url = (_useSSL ? "https://" : "http://") + $"{_ipAddress}:{_webApiPort}{_baseUri}stopSendRtp";
            try
            {
                req.Secret = this._secret;
                string reqData = JsonHelper.ToJson(req);
                var httpRet = NetHelper.HttpPostRequest(url, null, reqData, "utf-8", _httpClientTimeout);
                if (!string.IsNullOrEmpty(httpRet))
                {
                    if (UtilsHelper.HttpClientResponseIsNetWorkError(httpRet))
                    {
                        rs = new ResponseStruct()
                        {
                            Code = ErrorNumber.Sys_HttpClientTimeout,
                            Message = ErrorMessage.ErrorDic![ErrorNumber.Sys_HttpClientTimeout],
                        };
                        return null;
                    }

                    var resZLMediaKitResponseBase = JsonHelper.FromJson<ResZLMediaKitResponseBase>(httpRet);
                    if (resZLMediaKitResponseBase != null)
                    {
                        return resZLMediaKitResponseBase;
                    }

                    var resError = JsonHelper.FromJson<ResZLMediaKitErrorResponse>(httpRet);
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                        ExceptMessage = httpRet,
                        ExceptStackTrace = JsonHelper.ToJson(resError),
                    };
                }
                else
                {
                    rs = new ResponseStruct()
                    {
                        Code = ErrorNumber.MediaServer_WebApiDataExcept,
                        Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiDataExcept],
                    };
                }
            }
            catch (Exception ex)
            {
                rs = new ResponseStruct()
                {
                    Code = ErrorNumber.MediaServer_WebApiExcept,
                    Message = ErrorMessage.ErrorDic![ErrorNumber.MediaServer_WebApiExcept],
                    ExceptMessage = ex.Message,
                    ExceptStackTrace = ex.StackTrace,
                };
            }

            return null;
        }
    }
}
