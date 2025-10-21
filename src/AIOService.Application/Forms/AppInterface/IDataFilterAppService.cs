using System.Collections.Generic;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using Newtonsoft.Json.Linq;

public interface IDataFilterAppService : IApplicationService
{
    /// <summary>
    /// 获取查询列，列的dataindex为转换后的全局唯一别名
    /// </summary>
    /// <param name="formId"></param>
    /// <returns></returns>
    List<FormFieldDto> GetDisplayFields(string formId);
    /// <summary>
    /// 查询分页数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    PagedResultDto<JObject> Query(QryFormDataInput input);

    /// <summary>
    /// 查询包含显示列与分页数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    PagedDataWithFieldDto QueryAndReturnField(QryFormDataInput input);


    /// <summary>
    /// 筛选数据，不分页
    /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    List<JObject> FilterData(DataFilterDto input);
    /// <summary>
    /// 获取筛选后的数据行数
    /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件，从而进行权限管理，用于数据鉴权
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    int CountFilterData(DataFilterDto input);
        /// <summary>
    /// 获取筛选后的数据行数
    /// 若在ids中传入数据编号则会作为条件追加，可用于判断数据是否符合筛选条件，从而进行权限管理，用于数据鉴权
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    int CountData(QryFormDataInput input);

}
