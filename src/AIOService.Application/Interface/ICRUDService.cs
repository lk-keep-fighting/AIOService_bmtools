using Abp.Application.Services.Dto;
using AIOService.Interface.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Interface
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T1">添加、修改Dto类型</typeparam>
    /// <typeparam name="T2">主键类型</typeparam>
    public interface ICRUDService<TPrimaryKey, TEntity, TInput, TPagedResultListItemDto, TQueryInput> where TQueryInput : IQueryInput
    {
        TPrimaryKey Create(TInput input);
        void Update(TInput input);
        void Delete(TPrimaryKey id);
        TEntity GetItem(TPrimaryKey id);
        PagedResultDto<TPagedResultListItemDto> GetPagedList(TQueryInput input);
    }
}
