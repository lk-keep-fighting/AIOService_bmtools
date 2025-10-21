using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Events.Bus.Exceptions;
using Abp.Events.Bus.Handlers;
using Abp.UI;
using AIOService.Base;
using AIOService.Entities;
using System;

namespace AIOService.Exceptions
{
    public class ExceptionHandler : IEventHandler<AbpHandledExceptionData>, ITransientDependency
    {
        IRepository<AIOLog> _aioLogRepo;
        public ExceptionHandler(IRepository<AIOLog> aioLogRepo)
        {
            _aioLogRepo = aioLogRepo;
        }
        public void HandleEvent(AbpHandledExceptionData eventData)
        {
            Console.WriteLine(DateTime.Now.ToString() + "MSG===》" + eventData.Exception.Message);
            Console.WriteLine(DateTime.Now.ToString() + "InnerException===》" + eventData.Exception.InnerException);
            Console.WriteLine(DateTime.Now.ToString() + "StackTrace===》" + eventData.Exception.StackTrace);
            string Msg = "";
            /*
             * 900：系统异常,901：业务操作报错,902：第三方服务异常,100：服务调用日志（
            含Json输入参数、返回结果）
             */
            int code = LogType.lt900;
            if (eventData.Exception is UserFriendlyException)
            {
                UserFriendlyException userFriendly = (UserFriendlyException)eventData.Exception;
                if (userFriendly == null && userFriendly.Details == null) Msg = eventData.Exception.Message;
                else { Msg = userFriendly.Message + " " + userFriendly.Details; code = userFriendly.Code; }
            }
            else
            {
                Msg = eventData.Exception.Message;
            }
            _aioLogRepo.InsertAsync(new AIOLog() { Msg = Msg, Detail = eventData.Exception.StackTrace, LogType = code });
        }
    }
}
