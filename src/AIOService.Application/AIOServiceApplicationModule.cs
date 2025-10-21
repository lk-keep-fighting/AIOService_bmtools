using System.Collections.Generic;
using System.Text;
using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using AIOService.Authorization;
using AIOService.BusinessModelStore.BusinessModels;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Forms.Dto;
using AutoMapper;

namespace AIOService
{
    [DependsOn(
        typeof(AIOServiceCoreModule),
        typeof(AbpAutoMapperModule))]
    public class AIOServiceApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.MultiTenancy.IsEnabled = true;
            Configuration.Authorization.Providers.Add<AIOServiceAuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(AIOServiceApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg =>
                {
                    cfg.AddProfiles(thisAssembly);
                    cfg.CreateMap<Form, FormDto>().ForMember("CategoryName", opt => opt.MapFrom(src => Mapper.Map<string>(src.CategoryEntity.Name)))
                    .ForMember("Fields", opt => opt.MapFrom(src => Mapper.Map<List<FormFieldDto>>(src.FormFields)))
                  //.ForMember("OrderNo", opt => opt.MapFrom(src => Mapper.Map<string>(string.Format("{0:d2}{1:d3}",src.CategoryEntity.OrderNo,src.OrderNo))))
                  .ForMember("IconFile", opt => opt.MapFrom(src => Mapper.Map<string>(src.CategoryEntity.IconFile)));
                    cfg.CreateMap<PersistentObject, PersistentObjectDto>().ForMember("Fields", opt => opt.MapFrom(src => Mapper.Map<List<PersistentObjectDto>>(src.Fields)));
                }
            );
            //注册
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }
    }
}
