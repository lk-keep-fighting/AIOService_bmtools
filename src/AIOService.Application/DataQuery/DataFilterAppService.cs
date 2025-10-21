using System.Collections.Generic;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using Newtonsoft.Json.Linq;
using Abp.Authorization;
using AIOService.Core.FormEngine;

namespace AIOService.DataQuery
{

    /// <summary>
    /// 表单视图管理
    /// </summary>
    [AbpAuthorize]
    public class DataFilterAppService : AIOServiceAppServiceBase, IDataFilterAppService
    {

        DataFilter _dataFilter;
        public DataFilterAppService(DataFilter df)
        {
            _dataFilter = df;
        }
        /// <summary>
        /// 获取查询列，列的dataindex为转换后的全局唯一别名
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public List<FormFieldDto> GetDisplayFields(string formId)
        {
            return _dataFilter.QueryDisplayField(formId);
        }
        /// <summary>
        /// 查询分页数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultDto<JObject> Query(QryFormDataInput input)
        {
            var list = _dataFilter.Query(input, CurUserAuthInfo);
            return list;
        }
        /// <summary>
        /// 调试query，返回query相关sql
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public SqlBuilderDto DebugQuery(QryFormDataInput input)
        {
            return _dataFilter.DebugQuery(input, CurUserAuthInfo);
        }
        /// <summary>
        /// 查询包含显示列与分页数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedDataWithFieldDto QueryAndReturnField(QryFormDataInput input)
        {
            return _dataFilter.QueryAndReturnField(input, CurUserAuthInfo);
        }

        /// <summary>
        /// 获取筛选后的数据行数
        /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件，从而进行权限管理，用于数据鉴权
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public int CountData(QryFormDataInput input)
        {
            return _dataFilter.CountData(input, CurUserAuthInfo);
        }

        /// <summary>
        /// 筛选数据，不分页
        /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public List<JObject> FilterData(DataFilterDto input)
        {
            return _dataFilter.FilterData(input, CurUserAuthInfo);
        }
        /// <summary>
        /// 获取筛选后的数据行数
        /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件，从而进行权限管理，用于数据鉴权
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public int CountFilterData(DataFilterDto input)
        {
            return _dataFilter.CountFilterData(input, CurUserAuthInfo);
        }


    }
}
