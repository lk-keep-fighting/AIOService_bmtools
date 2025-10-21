using System;
using System.Collections.Generic;
using System.Text;
using Abp.Runtime.Session;

namespace AIOService.Extensions
{
   public interface IAbpSessionExtension:IAbpSession
    {
        string UserTeams { get; }
    }
}
