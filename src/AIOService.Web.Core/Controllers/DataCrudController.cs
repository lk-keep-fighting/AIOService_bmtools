using AIOService.Core.FormEngine;
using AIOService.Dto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace AIOService.Controllers
{
    [Route("data/{formId}/[action]")]
    public class DataCrudController : AIOServiceControllerBase
    {

        DataFilter _dataFilter;
        DataCrud _dataCrud;
        FormCrud _formCrud;

        public DataCrudController(
            DataFilter dataFilter,
            DataCrud dataCrud,
             FormCrud formCrud
        )
        {
            _dataFilter = dataFilter;
            _dataCrud = dataCrud;
            _formCrud = formCrud;
        }

        /// <summary>
        /// 创建数据，返回创建数据的主键
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        public string Add([FromRoute] string formId, [FromBody] JObject input)
        {
            InsertBuilderInput insertInput = new InsertBuilderInput();
            insertInput.FormId = formId;
            insertInput.Pars = input;
            return _formCrud.Create(insertInput);
        }
        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Route("{id}")]
        [HttpDelete]
        public bool Delete([FromRoute] string formId, [FromRoute] string id)
        {
            OperateInput4 input = new OperateInput4();
            input.FormId = formId;
            input.DataIds = new List<string>() { id };
            return _dataCrud.BatchDelete4(input);
        }
        // /// <summary>
        // /// 删除数据
        // /// </summary>
        // /// <param name="input"></param>
        // /// <returns></returns>
        // [HttpDelete]
        // public bool BatchDelete(OperateInput4 input)
        // {
        //     return _dataCrud.BatchDelete4(input);
        // }
        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Route("{id}")]
        [HttpPut]
        public bool Edit([FromRoute] string formId, [FromRoute] string id, [FromBody] JObject pars)
        {
            UpdateBuilderInput input = new UpdateBuilderInput();
            input.FormId = formId;
            input.DataIds = new List<string>() { id };
            input.Pars = pars;
            return _formCrud.Update(input) > 0;
        }
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost]
        public QueryResultDto<JObject> Query([FromRoute] string formId, [FromBody] QueryBuilderInput input)
        {
            input.FormId = formId;
            return _dataFilter.Filter(input);
        }
        [Route("{id}")]
        [HttpGet]
        public JObject Get([FromRoute] string formId, [FromRoute] string id)
        {
            QueryBuilderInput input = new QueryBuilderInput();
            input.FormId = formId;
            input.Ids = new List<string>() { id };
            return _dataFilter.Filter(input).Items?[0];
        }
    }
}
