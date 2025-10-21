using System;
using System.Collections.Generic;
using System.Text;
using AIOService.Dto;
using AIOService.Entities;
using Abp.Domain.Repositories;
using Abp.Application.Services.Dto;
using AIOService.Tags.Dto;
using Abp.UI;
using System.Linq;

namespace AIOService.Tags
{
    public class TypeTagAppService : AIOServiceAppServiceBase, ITypeTagAppService
    {
        IRepository<TypeTag, string> _typeTagRepository;
        public TypeTagAppService(IRepository<TypeTag, string> typeTagRepository)
        {
            _typeTagRepository = typeTagRepository;
        }

        public SyncDataResultDto<TypeTag> SyncData(SyncDataInput input)
        {
            SyncDataResultDto<TypeTag> dto = new SyncDataResultDto<TypeTag>();
            dto.DataList = _typeTagRepository.GetAllList(i => i.PId == input.TypeId);
            return dto;
        }

        public TypeTagDto Create(TypeTagDto input)
        {
            try
            {
                TypeTag entity = ObjectMapper.Map<TypeTag>(input);
                return ObjectMapper.Map<TypeTagDto>(_typeTagRepository.Insert(entity));
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.ToString());
            }
        }

        public void Delete(EntityDto<string> input)
        {
            _typeTagRepository.Delete(input.Id);
        }

        public TypeTagDto Get(EntityDto<string> input)
        {
            return ObjectMapper.Map<TypeTagDto>(_typeTagRepository.Get(input.Id));
        }

        public PagedResultDto<TypeTagDto> GetAll(QueryInput input)
        {
            try
            {
                IEnumerable<TypeTag> items;
                int count;
                if (string.IsNullOrEmpty(input.InputStr))
                {
                    items = _typeTagRepository.GetAllIncluding().AsEnumerable();
                    count = items.Count();
                }
                else
                {
                    items = _typeTagRepository.GetAllIncluding().Where(i => i.Id.Contains(input.InputStr) || i.Name.Contains(input.InputStr)).AsEnumerable();
                    count = items.Count();
                }
                items = items.OrderBy(i => i.Id).Skip(input.SkipCount).Take(input.MaxResultCount).ToList();
                return new PagedResultDto<TypeTagDto>(count, ObjectMapper.Map<List<TypeTagDto>>(items.ToList()));
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.StackTrace);
            }
        }


        public TypeTagDto Update(TypeTagDto input)
        {
            try
            {
                TypeTag entity = ObjectMapper.Map<TypeTag>(input);
                return ObjectMapper.Map<TypeTagDto>(_typeTagRepository.Update(entity));
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.ToString());
            }
        }

        public List<TypeTagDto> GetSelectList(string pId, string qryStr, int topNum)
        {
            try
            {
                topNum = topNum == 0 ? int.MaxValue : topNum;
                qryStr = qryStr == null ? "" : qryStr;
                return ObjectMapper.Map<List<TypeTagDto>>(_typeTagRepository.GetAllIncluding().Where(i => i.PId == pId && i.Name.Contains(qryStr)).Take(topNum).ToList());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
