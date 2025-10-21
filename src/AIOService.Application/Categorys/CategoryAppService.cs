using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using Abp.Domain.Repositories;
using System.Linq;
using AIOService.Categorys.Dto;
using Abp.UI;
using AIOService.IRepositories;

namespace AIOService.Categorys
{
    public class CategoryAppService : AIOServiceAppServiceBase, ICategoryAppService
    {
        private IRepository<Category, string> _categoryRepo;
        private ICategoryRepository _categoryRepostitory;
        public CategoryAppService(IRepository<Category, string> categoryRepo, ICategoryRepository categoryRepostitory)
        {
            _categoryRepo = categoryRepo;
            _categoryRepostitory = categoryRepostitory;
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public CategoryDto Create(CategoryDto input)
        {
            if (string.IsNullOrEmpty(input.Name))
            {
                throw new UserFriendlyException("未获取到参数值！");
            }
            //var qry = _categoryRepo.GetAll().Where(i=>i.Id==input.Id  && i.TenantId==AbpSession.TenantId);
            //if (qry!=null && qry.ToList().Count>0)
            //{
            //    throw new UserFriendlyException("此Id已存在，请重新录入！");
            //}
            try
            {
                input.PId = string.IsNullOrEmpty(input.PId) ? "0" : input.PId;
                //input.Id = DateTime.Now.ToString("yyMMddhhmmssffff");
                input.Id = Guid.NewGuid().ToString();
                input.TenantId = AbpSession.TenantId;
                _categoryRepo.Insert(new Category()
                {
                    Id = input.Id,
                    Name = input.Name,
                    PId = input.PId,
                    TenantId = input.TenantId,
                    OrderNo = input.OrderNo ?? 0,
                    IconFile = input.IconFile
                });
                return input;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }

        }
        /// <summary>
        /// 删除(删除父级同时，删除子级)
        /// </summary>
        /// <param name="input">传Id</param>
        public void Delete(EntityDto<string> input)
        {
            List<string> list = null;

            if (!string.IsNullOrEmpty(input.Id) && input.Id != "0")
            {
                list = _categoryRepostitory.GetChildrenByIds(input, AbpSession.TenantId);
            }
            if (list == null) list = new List<string>();
            list.Add(input.Id);

            if (string.IsNullOrEmpty(input.Id) && input.Id == "0")
            {
                throw new UserFriendlyException("未获取到参数值！");
            }
            try
            {
                _categoryRepo.Delete(i => list.Contains(i.Id) && i.TenantId == AbpSession.TenantId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }

            //if (!_categoryRepostitory.Delete(input,AbpSession.TenantId,out Msg))
            //{
            //    throw new UserFriendlyException(Msg);
            //}
        }
        /// <summary>
        /// 查询所有集合
        /// </summary>
        /// <param name="input">占不用传参数</param>
        /// <returns></returns>
        public List<CategoryDto> QryAll(string pid)
        {
            return QryFormatedMenusList(new QueryCategoryInput() { TenantId = AbpSession.TenantId, Id = pid });
        }

        public List<CategoryDto> GetSelectList(string pId, string qryStr, int topNum)
        {
            try
            {
                topNum = topNum == 0 ? int.MaxValue : topNum;
                qryStr = qryStr == null ? "" : qryStr;
                return ObjectMapper.Map<List<CategoryDto>>(_categoryRepo.GetAllIncluding().Where(i => i.PId == pId && i.Name.Contains(qryStr)).Take(topNum).OrderBy(i => i.OrderNo).ToList());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public CategoryDto Update(CategoryDto input)
        {
            var list = _categoryRepo.GetAllIncluding().Where(i => i.Id == input.Id);
            if (list == null || list.Count() == 0) Logger.Warn("此[" + input.Name + "]已被删除！");
            list = null;
            input.TenantId = AbpSession.TenantId;
            var rst = _categoryRepo.Update(new Category()
            {
                Id = input.Id,
                Name = input.Name,
                PId = input.PId,
                TenantId = AbpSession.TenantId,
                OrderNo = input.OrderNo ?? 0,
                IconFile = input.IconFile
            });
            if (rst == null || string.IsNullOrEmpty(rst.Id))
            {
                Logger.Warn(string.Format("修改失败！"));
            }
            return ObjectMapper.Map<CategoryDto>(rst);
        }
        /// <summary>
        /// 获取单个分类实体,不包含子级
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public CategoryDto QryModel(EntityDto<string> input)
        {
            var model = _categoryRepostitory.GetAllIncluding().Where(i => i.Id == input.Id && i.TenantId == AbpSession.TenantId);
            if (model == null || model.Count() == 0)
            {
                Logger.Warn(string.Format("获取数据失败！"));
                return new CategoryDto();
            }
            return ObjectMapper.Map<CategoryDto>(model);
        }
        /// <summary>
        /// 获取单个分类实体,返回中包括所有子级集合
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public CategoryDto Get(EntityDto<string> input)
        {
            //if (AbpSession == null || AbpSession.UserId == null)
            //{
            //    Logger.Warn(string.Format("请先登录！"));
            //}
            var model = _categoryRepostitory.GetAllIncluding().Where(i => i.Id == input.Id && i.TenantId == AbpSession.TenantId);
            if (model == null || model.Count() == 0)
            {
                Logger.Warn(string.Format("获取数据失败！"));
                return new CategoryDto();
            }
            CategoryDto menu = ObjectMapper.Map<CategoryDto>(model.ToList()[0]);
            menu.Children = QryFormatedMenusList(new QueryCategoryInput() { TenantId = AbpSession.TenantId, Id = input.Id });   //获取子菜单
            return menu;
        }
        /// <summary>
        /// 获取格式化的分类，具有上下级关系
        /// </summary>
        /// <param name="input">传Id</param>
        /// <returns></returns>
        public List<CategoryDto> QryFormatedMenusList(QueryCategoryInput input)
        {
            List<CategoryDto> menus = new List<CategoryDto>();
            var list = _categoryRepo.GetAllIncluding().Where(i => i.TenantId == input.TenantId);
            var MList = list.Where(i => i.TenantId == input.TenantId && i.PId == input.Id).OrderBy(i => i.PId);
            if (MList == null || MList.Count() == 0) return menus;
            MList.ToList().ForEach(i =>
            {
                var dto = ObjectMapper.Map<CategoryDto>(i);
                dto.Children = GetFormatedMenusChildrenList(ObjectMapper.Map<List<Entities.Category>>(list), new QueryCategoryInput() { TenantId = input.TenantId, Id = dto.Id });
                menus.Add(dto);
            });
            return menus;
        }
        /// <summary>
        /// 递归，获取子级
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private List<CategoryDto> GetFormatedMenusChildrenList(List<Entities.Category> l, QueryCategoryInput input)
        {
            List<CategoryDto> MList = new List<CategoryDto>();
            var list = l.Where(i => i.TenantId == input.TenantId && i.PId == input.Id);
            if (list == null || list.Count() == 0) return MList;
            list.ToList().ForEach(i =>
            {
                var dto = ObjectMapper.Map<CategoryDto>(i);
                dto.Children = GetFormatedMenusChildrenList(l, new QueryCategoryInput() { TenantId = input.TenantId, Id = dto.Id });
                MList.Add(dto);
            });
            return MList;
        }
    }
}
