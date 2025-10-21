using Abp.Zero.EntityFrameworkCore;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using AIOService.BusinessModelStore.BusinessModels;
using AIOService.ChartStore.Charts;
using AIOService.ConfigStore.Configs;
using AIOService.Entities;
using AIOService.MultiTenancy;
using AIOService.PageStore.Pages;
using Microsoft.EntityFrameworkCore;

namespace AIOService.EntityFrameworkCore
{
    public class AIOServiceDbContext : AbpZeroDbContext<Tenant, Role, User, AIOServiceDbContext>
    {
        /* Define a DbSet for each entity of the application */
        public DbSet<Category> Categorys { get; set; }
        //public DbSet<R_Executor_User> R_Executor_User { get; set; }
        public DbSet<Form> Form { get; set; }
        public DbSet<AioApp> AioApp { get; set; }
        public DbSet<AioMenu> AioMenu { get; set; }
        public DbSet<AioPage> AioPage { get; set; }
        public DbSet<PageEngine> AioPageEngine { get; set; }
        public DbSet<AioPageArea> AioPageArea { get; set; }
        public DbSet<AioChart> AioChart { get; set; }
        public DbSet<AppUserRole> AioAppUserRole { get; set; }
        public DbSet<AioView> AioView { get; set; }
        public DbSet<AioViewPart> AioViewPart { get; set; }
        public DbSet<AioConfig> AioConfig { get; set; }
        // public DbSet<PersistentObject> PersistentObject { get; set; }
        // public DbSet<PersistentObjectField> PersistentObjectField { get; set; }

        /// <summary>
        /// 表单连接信息，用于跨库业务
        /// </summary>
        /// <value></value>
        public DbSet<FormConnection> FormConnection { get; set; }
        //public DbSet<FormData> FormDatas { get; set; }
        public DbSet<FormField> FormField { get; set; }
        //public DbSet<FileRecord> FileRecord { get; set; }
        public DbSet<FileResource> FileResource { get; set; }
        public DbSet<FormDataSource> FormDataSources { get; set; }
        public DbSet<FormOperate> FormOperate { get; set; }
        public DbSet<FormOperateStep> FormOperateStep { get; set; }
        public DbSet<FormOperateDataShare> FormOperateDataShare { get; set; }
        public DbSet<FormOperateParameter> FormOperateParameter { get; set; }
        public DbSet<FormVisibility> FormVisibility { get; set; }
        public DbSet<FormVisibilityDetail> FormVisibilityDetail { get; set; }
        public DbSet<AIOLog> AIOLog { get; set; }
        public DbSet<MenuUserRole> MenuUserRole { get; set; }
        public DbSet<DataLifeCycle> DataLifeCycle { get; set; }
        public DbSet<TypeTag> TypeTag { get; set; }
        // public DbSet<Tag> Tags { get; set; }
        //public DbSet<OperLog> OperLog { get; set; }
        public DbSet<FormFieldRulePart> FormFieldRulePart { get; set; }
        public DbSet<FormForeignKey> FormForeignKey { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<FormUserRole> FormUserRole { get; set; }
        public DbSet<FormOperateUserRole> FormOperateUserRole { get; set; }
        public DbSet<FormVisibilityUserRole> FormVisibilityUserRole { get; set; }

        // public DbSet<API> APIs { get; set; }
        // public DbSet<Process> Processes { get; set; }
        // public DbSet<ProcessNode> ProcessNodes { get; set; }
        // public DbSet<ProcessInstance> ProcessInstances { get; set; }
        // public DbSet<ProcessInstanceRecord> ProcessInstanceRecords { get; set; }
        // public DbSet<TemplateFormOperate> TemplateFormOperate { get; set; }
        public DbSet<AioDataShare> AioDataShare { get; set; }

        public DbSet<FormPrint> FormPrint { get; set; }

        // public DbSet<AIO_Dic_FlowState> AIO_Dic_FlowState { get; set; }
        // public DbSet<AIO_Dic_SystemType> AIO_Dic_SystemType { get; set; }

        // public DbSet<AIO_Sys_ApprovalCondition> AIO_Sys_ApprovalCondition { get; set; }
        // public DbSet<AIO_Sys_ApprovalExample> AIO_Sys_ApprovalExample { get; set; }
        // public DbSet<AIO_Sys_ApprovalExampleProgress> AIO_Sys_ApprovalExampleProgress { get; set; }
        // public DbSet<AIO_Sys_ApprovalExampleRecord> AIO_Sys_ApprovalExampleRecord { get; set; }
        // public DbSet<AIO_Sys_ApprovalLevelNodes> AIO_Sys_ApprovalLevelNodes { get; set; }
        // public DbSet<AIO_Sys_Approvals> AIO_Sys_Approvals { get; set; }
        // public DbSet<AIO_Sys_ApprovalTigger> AIO_Sys_ApprovalTigger { get; set; }

        public AIOServiceDbContext(DbContextOptions<AIOServiceDbContext> options)
             : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<MenuUserRole>().Property(p => p.Type).HasDefaultValue(2);
        }
    }
}
