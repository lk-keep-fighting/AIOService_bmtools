CREATE DATABASE aio_lowcode
DEFAULT CHARACTER set utf8
DEFAULT COLLATE utf8_bin;
USE aio_lowcode;

CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(95) NOT NULL,
    `ProductVersion` varchar(32) NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
);

CREATE TABLE `AbpAuditLogs` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `TenantId` int NULL,
    `UserId` bigint NULL,
    `ServiceName` varchar(256) NULL,
    `MethodName` varchar(256) NULL,
    `Parameters` varchar(1024) NULL,
    `ExecutionTime` datetime(6) NOT NULL,
    `ExecutionDuration` int NOT NULL,
    `ClientIpAddress` varchar(64) NULL,
    `ClientName` varchar(128) NULL,
    `BrowserInfo` varchar(512) NULL,
    `Exception` varchar(2000) NULL,
    `ImpersonatorUserId` bigint NULL,
    `ImpersonatorTenantId` int NULL,
    `CustomData` varchar(2000) NULL,
    CONSTRAINT `PK_AbpAuditLogs` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpBackgroundJobs` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `JobType` varchar(512) NOT NULL,
    `JobArgs` longtext NOT NULL,
    `TryCount` smallint NOT NULL,
    `NextTryTime` datetime(6) NOT NULL,
    `LastTryTime` datetime(6) NULL,
    `IsAbandoned` bit NOT NULL,
    `Priority` tinyint unsigned NOT NULL,
    CONSTRAINT `PK_AbpBackgroundJobs` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpEditions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `Name` varchar(32) NOT NULL,
    `DisplayName` varchar(64) NOT NULL,
    CONSTRAINT `PK_AbpEditions` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpEntityChangeSets` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `BrowserInfo` varchar(512) NULL,
    `ClientIpAddress` varchar(64) NULL,
    `ClientName` varchar(128) NULL,
    `CreationTime` datetime(6) NOT NULL,
    `ExtensionData` longtext NULL,
    `ImpersonatorTenantId` int NULL,
    `ImpersonatorUserId` bigint NULL,
    `Reason` varchar(256) NULL,
    `TenantId` int NULL,
    `UserId` bigint NULL,
    CONSTRAINT `PK_AbpEntityChangeSets` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpLanguages` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `TenantId` int NULL,
    `Name` varchar(10) NOT NULL,
    `DisplayName` varchar(64) NOT NULL,
    `Icon` varchar(128) NULL,
    `IsDisabled` bit NOT NULL,
    CONSTRAINT `PK_AbpLanguages` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpLanguageTexts` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `TenantId` int NULL,
    `LanguageName` varchar(10) NOT NULL,
    `Source` varchar(128) NOT NULL,
    `Key` varchar(256) NOT NULL,
    `Value` longtext NOT NULL,
    CONSTRAINT `PK_AbpLanguageTexts` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpNotifications` (
    `Id` char(36) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `NotificationName` varchar(96) NOT NULL,
    `Data` longtext NULL,
    `DataTypeName` varchar(512) NULL,
    `EntityTypeName` varchar(250) NULL,
    `EntityTypeAssemblyQualifiedName` varchar(512) NULL,
    `EntityId` varchar(96) NULL,
    `Severity` tinyint unsigned NOT NULL,
    `UserIds` longtext NULL,
    `ExcludedUserIds` longtext NULL,
    `TenantIds` longtext NULL,
    CONSTRAINT `PK_AbpNotifications` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpNotificationSubscriptions` (
    `Id` char(36) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `NotificationName` varchar(96) NULL,
    `EntityTypeName` varchar(250) NULL,
    `EntityTypeAssemblyQualifiedName` varchar(512) NULL,
    `EntityId` varchar(96) NULL,
    CONSTRAINT `PK_AbpNotificationSubscriptions` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpOrganizationUnits` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `TenantId` int NULL,
    `ParentId` bigint NULL,
    `Code` varchar(95) NOT NULL,
    `DisplayName` varchar(128) NOT NULL,
    CONSTRAINT `PK_AbpOrganizationUnits` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId` FOREIGN KEY (`ParentId`) REFERENCES `AbpOrganizationUnits` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AbpTenantNotifications` (
    `Id` char(36) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `NotificationName` varchar(96) NOT NULL,
    `Data` longtext NULL,
    `DataTypeName` varchar(512) NULL,
    `EntityTypeName` varchar(250) NULL,
    `EntityTypeAssemblyQualifiedName` varchar(512) NULL,
    `EntityId` varchar(96) NULL,
    `Severity` tinyint unsigned NOT NULL,
    CONSTRAINT `PK_AbpTenantNotifications` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserAccounts` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `UserLinkId` bigint NULL,
    `UserName` varchar(256) NULL,
    `EmailAddress` varchar(256) NULL,
    `LastLoginTime` datetime(6) NULL,
    CONSTRAINT `PK_AbpUserAccounts` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserLoginAttempts` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `TenantId` int NULL,
    `TenancyName` varchar(64) NULL,
    `UserId` bigint NULL,
    `UserNameOrEmailAddress` varchar(255) NULL,
    `ClientIpAddress` varchar(64) NULL,
    `ClientName` varchar(128) NULL,
    `BrowserInfo` varchar(512) NULL,
    `Result` tinyint unsigned NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    CONSTRAINT `PK_AbpUserLoginAttempts` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserNotifications` (
    `Id` char(36) NOT NULL,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `TenantNotificationId` char(36) NOT NULL,
    `State` int NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    CONSTRAINT `PK_AbpUserNotifications` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioApp` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(50) NULL,
    `Icon` longtext NULL,
    `OrderNo` int NOT NULL,
    `IsDeleted` bit NOT NULL,
    CONSTRAINT `PK_AioApp` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioCategories` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(50) NULL,
    `PId` varchar(20) NULL,
    `TenantId` int NULL,
    `IsDeleted` bit NOT NULL,
    `OrderNo` int NOT NULL,
    `IconFile` varchar(150) NULL,
    CONSTRAINT `PK_AioCategories` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioDataLifeCycle` (
    `Id` varchar(20) NOT NULL,
    `Name` varchar(50) NOT NULL,
    `PId` varchar(20) NULL,
    `Memo` varchar(20) NULL,
    CONSTRAINT `PK_AioDataLifeCycle` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioDataShare` (
    `Id` varchar(255) NOT NULL,
    `FormId` varchar(36) NULL,
    `RelaFormIds` varchar(300) NULL,
    `TenantId` int NULL,
    `Filters` longtext NULL,
    `DataIds` longtext NULL,
    `TopRow` int NOT NULL,
    `CreatorUserId` bigint NOT NULL,
    `CreationTime` datetime(6) NULL,
    `ModifierUserId` bigint NULL,
    `ModificationTime` datetime(6) NULL,
    CONSTRAINT `PK_AioDataShare` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioException` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `Msg` longtext NULL,
    `LogType` int NOT NULL,
    `Detail` longtext NULL,
    `IsDeleted` bit NOT NULL,
    CONSTRAINT `PK_AioException` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormConnection` (
    `Id` varchar(36) NOT NULL,
    `Server` varchar(50) NULL,
    `Uid` varchar(50) NULL,
    `Pwd` varchar(50) NULL,
    `DataBase` varchar(50) NULL,
    `ConnectionString` varchar(500) NULL,
    `DbType` int NOT NULL,
    CONSTRAINT `PK_AioFormConnection` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormDataSource` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `Name` varchar(30) NULL,
    `FieldId` int NOT NULL,
    `ShareTo` longtext NULL,
    CONSTRAINT `PK_AioFormDataSource` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormFieldRulePart` (
    `Id` varchar(36) NOT NULL,
    `FormId` varchar(36) NULL,
    `FieldId` varchar(36) NULL,
    `PartValue` longtext NULL,
    `Index` int NOT NULL,
    `TenantId` int NULL,
    CONSTRAINT `PK_AioFormFieldRulePart` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormForeignKey` (
    `Id` varchar(36) NOT NULL,
    `ForeignFormId` varchar(36) NULL,
    `ForeignKey` varchar(36) NULL,
    `FormId` varchar(36) NULL,
    `FieldId` varchar(36) NULL,
    `TenantId` int NULL,
    `OrderNo` int NOT NULL,
    CONSTRAINT `PK_AioFormForeignKey` PRIMARY KEY (`Id`)
);

CREATE TABLE `aioformoperatedatashare` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `OperateId` bigint NOT NULL,
    `ValuePath` longtext NULL,
    `Parameter` longtext NULL,
    `DataType` longtext NULL,
    `Type` longtext NULL,
    CONSTRAINT `PK_aioformoperatedatashare` PRIMARY KEY (`Id`)
);

CREATE TABLE `aioformoperateparameter` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `OperateId` bigint NOT NULL,
    `ParameterType` longtext NULL,
    `ApiParameter` longtext NULL,
    `Value` longtext NULL,
    `OrderNum` int NOT NULL,
    CONSTRAINT `PK_aioformoperateparameter` PRIMARY KEY (`Id`)
);

CREATE TABLE `aioformoperatestep` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `OperateId` bigint NOT NULL,
    `PId` bigint NOT NULL,
    `OrderNo` int NOT NULL,
    `Is_deleted` bit NOT NULL,
    CONSTRAINT `PK_aioformoperatestep` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormPrint` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(50) NULL,
    `FormId` varchar(36) NULL,
    `TemplateType` varchar(10) NULL,
    `Template` longtext NULL,
    `Style` longtext NULL,
    CONSTRAINT `PK_AioFormPrint` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormVisibility` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `Name` varchar(40) NULL,
    `FormId` longtext NOT NULL,
    `VisibleUsers` longtext NULL,
    `VisibleGroup` longtext NULL,
    `IsDefault` bit NULL,
    `TypeId` int NULL,
    `OrderNo` int NULL,
    `CreatorUserId` bigint NULL,
    `CreationTime` datetime(6) NULL,
    CONSTRAINT `PK_AioFormVisibility` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioTypeTag` (
    `Id` varchar(20) NOT NULL,
    `Name` longtext NULL,
    `PId` varchar(20) NULL,
    `Memo` varchar(20) NULL,
    `IsActive` bit NOT NULL,
    CONSTRAINT `PK_AioTypeTag` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioView` (
    `Id` varchar(36) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `Name` varchar(300) NULL,
    `LayoutType` int NOT NULL,
    `ImgPath` longtext NULL,
    CONSTRAINT `PK_AioView` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpFeatures` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `Name` varchar(128) NOT NULL,
    `Value` varchar(2000) NOT NULL,
    `Discriminator` longtext NOT NULL,
    `EditionId` int NULL,
    CONSTRAINT `PK_AbpFeatures` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AbpFeatures_AbpEditions_EditionId` FOREIGN KEY (`EditionId`) REFERENCES `AbpEditions` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AbpEntityChanges` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `ChangeTime` datetime(6) NOT NULL,
    `ChangeType` tinyint unsigned NOT NULL,
    `EntityChangeSetId` bigint NOT NULL,
    `EntityId` varchar(48) NULL,
    `EntityTypeFullName` varchar(192) NULL,
    `TenantId` int NULL,
    CONSTRAINT `PK_AbpEntityChanges` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AbpEntityChanges_AbpEntityChangeSets_EntityChangeSetId` FOREIGN KEY (`EntityChangeSetId`) REFERENCES `AbpEntityChangeSets` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AioAppUserRole` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `AppId` varchar(36) NULL,
    `UserId` bigint NULL,
    `RoleId` int NULL,
    `Type` int NOT NULL,
    `Personalize` longtext NULL,
    CONSTRAINT `PK_AioAppUserRole` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioAppUserRole_AioApp_AppId` FOREIGN KEY (`AppId`) REFERENCES `AioApp` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioForm` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(40) NULL,
    `CategoryId` varchar(36) NULL,
    `TableName` varchar(300) NULL,
    `Memo` longtext NULL,
    `TypeId` longtext NULL,
    `DlcId` varchar(20) NULL,
    `PrimaryKey` varchar(50) NULL,
    `MutiTenantEnable` bit NOT NULL DEFAULT FALSE,
    `TenantId` int NULL,
    `ConnectionId` varchar(36) NULL,
    `VisibleGroup` longtext NULL,
    `VisibleUsers` longtext NULL,
    `ManagementGroup` longtext NULL,
    `ManagementUsers` longtext NULL,
    `IsDeleted` bit NOT NULL,
    `OrderNo` int NOT NULL,
    `ViewType` longtext NULL,
    `ViewSource` longtext NULL,
    CONSTRAINT `PK_AioForm` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioForm_AioCategories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `AioCategories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioForm_AioFormConnection_ConnectionId` FOREIGN KEY (`ConnectionId`) REFERENCES `AioFormConnection` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioForm_AioDataLifeCycle_DlcId` FOREIGN KEY (`DlcId`) REFERENCES `AioDataLifeCycle` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioFormVisibilityDetail` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `FormVisibilityId` bigint NOT NULL,
    `FieldId` varchar(36) NULL,
    `Filter` longtext NULL,
    `TypeId` varchar(20) NULL,
    `IsReverse` bit NULL,
    `DataType` varchar(20) NULL,
    `GridRowColor` varchar(30) NULL,
    CONSTRAINT `PK_AioFormVisibilityDetail` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormVisibilityDetail_AioFormVisibility_FormVisibilityId` FOREIGN KEY (`FormVisibilityId`) REFERENCES `AioFormVisibility` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AioFileResource` (
    `Id` varchar(128) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `Name` varchar(500) NULL,
    `TypeTagID` varchar(20) NULL,
    `FilePath` varchar(500) NULL,
    `FileUrl` varchar(500) NULL,
    CONSTRAINT `PK_AioFileResource` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFileResource_AioTypeTag_TypeTagID` FOREIGN KEY (`TypeTagID`) REFERENCES `AioTypeTag` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioViewPart` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `VId` varchar(36) NULL,
    `ComponentId` varchar(36) NULL,
    `Title` varchar(50) NULL,
    `ExtensionPoint` longtext NULL,
    `ExtensionPointSetting` longtext NULL,
    `DataSourceType` int NOT NULL,
    `DataSourceId` varchar(36) NULL,
    `Row` int NOT NULL,
    `Col` int NOT NULL,
    `Height` varchar(32) NULL,
    `Width` varchar(32) NULL,
    CONSTRAINT `PK_AioViewPart` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioViewPart_AioView_VId` FOREIGN KEY (`VId`) REFERENCES `AioView` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AbpEntityPropertyChanges` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `EntityChangeId` bigint NOT NULL,
    `NewValue` varchar(512) NULL,
    `OriginalValue` varchar(512) NULL,
    `PropertyName` varchar(96) NULL,
    `PropertyTypeFullName` varchar(192) NULL,
    `TenantId` int NULL,
    CONSTRAINT `PK_AbpEntityPropertyChanges` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AbpEntityPropertyChanges_AbpEntityChanges_EntityChangeId` FOREIGN KEY (`EntityChangeId`) REFERENCES `AbpEntityChanges` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AioFormField` (
    `Id` varchar(36) NOT NULL,
    `FormId` varchar(36) NULL,
    `Name` varchar(50) NULL,
    `Tip` varchar(100) NULL,
    `Type` varchar(20) NULL,
    `DefaultValue` varchar(100) NULL,
    `DataType` int NOT NULL,
    `Formatter` longtext NULL,
    `RelaType` varchar(20) NULL,
    `RelaKeys` longtext NULL,
    `RelaFieldId` varchar(36) NULL,
    `RelaTable` varchar(36) NULL,
    `RelaTableFieldId` varchar(36) NULL,
    `RelaPageSize` int NULL,
    `NameSql` longtext NULL,
    `WhereSql` longtext NULL,
    `RelaFilters` longtext NULL,
    `DataIndex` varchar(100) NULL,
    `Required` bit NOT NULL,
    `IsReadOnly` bit NULL,
    `OrderNo` int NULL,
    `Row` int NULL,
    `Width` varchar(10) NULL,
    `Height` varchar(10) NULL,
    `LayoutGroupName` varchar(20) NULL,
    `IsDeleted` bit NOT NULL,
    `IsColumn` bit NOT NULL,
    `isUnique` bit NULL,
    `DataLength` int NULL,
    `X` int NULL,
    `Y` int NULL,
    `W` int NULL,
    `H` int NULL,
    CONSTRAINT `PK_AioFormField` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormField_AioForm_FormId` FOREIGN KEY (`FormId`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioFormField_AioFormField_RelaFieldId` FOREIGN KEY (`RelaFieldId`) REFERENCES `AioFormField` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioFormField_AioForm_RelaTable` FOREIGN KEY (`RelaTable`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioFormOperate` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `Name` varchar(50) NULL,
    `FormId` varchar(36) NOT NULL,
    `Code` varchar(36) NULL,
    `TypeId` varchar(20) NULL,
    `ApiAddress` longtext NULL,
    `IsAsync` bit NULL,
    `Parameters` longtext NULL,
    `VisibleGroup` longtext NULL,
    `VisibleUsers` longtext NULL,
    `IsDeleted` bit NOT NULL,
    `OrderNo` int NOT NULL,
    `ParsFormId` varchar(36) NULL,
    `ParsFieldIds` longtext NULL,
    `DataIndex` int NULL,
    `DataFilter` longtext NULL,
    `Workflow` longtext NULL,
    CONSTRAINT `PK_AioFormOperate` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormOperate_AioForm_FormId` FOREIGN KEY (`FormId`) REFERENCES `AioForm` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AioMenu` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(20) NULL,
    `Icon` varchar(20) NULL,
    `ViewType` int NOT NULL,
    `ViewId` varchar(36) NULL,
    `Path` longtext NULL,
    `PId` varchar(36) NULL,
    `AppId` varchar(36) NULL,
    `OrderNo` int NULL,
    `Target` int NOT NULL,
    `Code` varchar(36) NULL,
    CONSTRAINT `PK_AioMenu` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioMenu_AioApp_AppId` FOREIGN KEY (`AppId`) REFERENCES `AioApp` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioMenu_AioMenu_PId` FOREIGN KEY (`PId`) REFERENCES `AioMenu` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioMenu_AioForm_ViewId` FOREIGN KEY (`ViewId`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioMenuUserRole` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `MenuId` varchar(36) NULL,
    `UserId` bigint NULL,
    `RoleId` int NULL,
    `AppId` varchar(36) NULL,
    `Type` int NOT NULL DEFAULT 2,
    `Personalize` longtext NULL,
    CONSTRAINT `PK_AioMenuUserRole` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioMenuUserRole_AioApp_AppId` FOREIGN KEY (`AppId`) REFERENCES `AioApp` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioMenuUserRole_AioMenu_MenuId` FOREIGN KEY (`MenuId`) REFERENCES `AioMenu` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AbpTenants` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `TenancyName` varchar(64) NOT NULL,
    `Name` varchar(128) NOT NULL,
    `ConnectionString` varchar(1024) NULL,
    `IsActive` bit NOT NULL,
    `EditionId` int NULL,
    `IconFile` varchar(500) NULL,
    CONSTRAINT `PK_AbpTenants` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AbpTenants_AbpEditions_EditionId` FOREIGN KEY (`EditionId`) REFERENCES `AbpEditions` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AbpPermissions` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `Name` varchar(128) NOT NULL,
    `IsGranted` bit NOT NULL,
    `Discriminator` longtext NOT NULL,
    `RoleId` int NULL,
    `UserId` bigint NULL,
    CONSTRAINT `PK_AbpPermissions` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpRoleClaims` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `RoleId` int NOT NULL,
    `ClaimType` varchar(256) NULL,
    `ClaimValue` longtext NULL,
    CONSTRAINT `PK_AbpRoleClaims` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioFormOperateUserRole` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `OperateId` bigint NOT NULL,
    `FormId` varchar(36) NULL,
    `UserId` bigint NULL,
    `RoleId` int NULL,
    CONSTRAINT `PK_AioFormOperateUserRole` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormOperateUserRole_AioForm_FormId` FOREIGN KEY (`FormId`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioFormOperateUserRole_AioFormOperate_OperateId` FOREIGN KEY (`OperateId`) REFERENCES `AioFormOperate` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AioFormUserRole` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `FormId` varchar(36) NULL,
    `UserId` bigint NULL,
    `RoleId` int NULL,
    `Type` int NOT NULL,
    CONSTRAINT `PK_AioFormUserRole` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormUserRole_AioForm_FormId` FOREIGN KEY (`FormId`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioFormVisibilityUserRole` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `FormVisibilityId` bigint NOT NULL,
    `UserId` bigint NULL,
    `RoleId` int NULL,
    CONSTRAINT `PK_AioFormVisibilityUserRole` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormVisibilityUserRole_AioFormVisibility_FormVisibilityId` FOREIGN KEY (`FormVisibilityId`) REFERENCES `AioFormVisibility` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `AbpRoles` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `TenantId` int NULL,
    `Name` varchar(32) NOT NULL,
    `DisplayName` varchar(64) NOT NULL,
    `IsStatic` bit NOT NULL,
    `IsDefault` bit NOT NULL,
    `NormalizedName` varchar(32) NOT NULL,
    `ConcurrencyStamp` varchar(128) NULL,
    `Description` longtext NULL,
    CONSTRAINT `PK_AbpRoles` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpSettings` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `TenantId` int NULL,
    `UserId` bigint NULL,
    `Name` varchar(256) NOT NULL,
    `Value` varchar(2000) NULL,
    CONSTRAINT `PK_AbpSettings` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserClaims` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `ClaimType` varchar(256) NULL,
    `ClaimValue` longtext NULL,
    CONSTRAINT `PK_AbpUserClaims` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserLogins` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `LoginProvider` varchar(128) NOT NULL,
    `ProviderKey` varchar(256) NOT NULL,
    CONSTRAINT `PK_AbpUserLogins` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserOrganizationUnits` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `OrganizationUnitId` bigint NOT NULL,
    `IsDeleted` bit NOT NULL,
    CONSTRAINT `PK_AbpUserOrganizationUnits` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserRoles` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `RoleId` int NOT NULL,
    CONSTRAINT `PK_AbpUserRoles` PRIMARY KEY (`Id`)
);

CREATE TABLE `AbpUserTokens` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `TenantId` int NULL,
    `UserId` bigint NOT NULL,
    `LoginProvider` varchar(128) NULL,
    `Name` varchar(128) NULL,
    `Value` varchar(512) NULL,
    CONSTRAINT `PK_AbpUserTokens` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioCompany` (
    `_id` varchar(36) NOT NULL,
    `Name` longtext NULL,
    `TypeId` longtext NULL,
    `UserId` bigint NOT NULL,
    CONSTRAINT `PK_AioCompany` PRIMARY KEY (`_id`)
);

CREATE TABLE `AbpUsers` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `AuthenticationSource` varchar(64) NULL,
    `UserName` varchar(256) NOT NULL,
    `TenantId` int NULL,
    `EmailAddress` varchar(256) NOT NULL,
    `Name` varchar(32) NOT NULL,
    `Surname` varchar(32) NOT NULL,
    `Password` varchar(128) NOT NULL,
    `EmailConfirmationCode` varchar(328) NULL,
    `PasswordResetCode` varchar(328) NULL,
    `LockoutEndDateUtc` datetime(6) NULL,
    `AccessFailedCount` int NOT NULL,
    `IsLockoutEnabled` bit NOT NULL,
    `PhoneNumber` varchar(32) NULL,
    `IsPhoneNumberConfirmed` bit NOT NULL,
    `SecurityStamp` varchar(128) NULL,
    `IsTwoFactorEnabled` bit NOT NULL,
    `IsEmailConfirmed` bit NOT NULL,
    `IsActive` bit NOT NULL,
    `LastLoginTime` datetime(6) NULL,
    `NormalizedUserName` varchar(256) NOT NULL,
    `NormalizedEmailAddress` varchar(256) NOT NULL,
    `ConcurrencyStamp` varchar(128) NULL,
    `LoginInCompanyId` varchar(36) NULL,
    `EmployeeId` varchar(36) NULL,
    `WebUserId` varchar(36) NULL,
    CONSTRAINT `PK_AbpUsers` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AbpUsers_AbpUsers_CreatorUserId` FOREIGN KEY (`CreatorUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AbpUsers_AbpUsers_DeleterUserId` FOREIGN KEY (`DeleterUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AbpUsers_AbpUsers_LastModifierUserId` FOREIGN KEY (`LastModifierUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AbpUsers_AioCompany_LoginInCompanyId` FOREIGN KEY (`LoginInCompanyId`) REFERENCES `AioCompany` (`_id`) ON DELETE RESTRICT
);

CREATE INDEX `IX_AbpAuditLogs_TenantId_ExecutionDuration` ON `AbpAuditLogs` (`TenantId`, `ExecutionDuration`);

CREATE INDEX `IX_AbpAuditLogs_TenantId_ExecutionTime` ON `AbpAuditLogs` (`TenantId`, `ExecutionTime`);

CREATE INDEX `IX_AbpAuditLogs_TenantId_UserId` ON `AbpAuditLogs` (`TenantId`, `UserId`);

CREATE INDEX `IX_AbpBackgroundJobs_IsAbandoned_NextTryTime` ON `AbpBackgroundJobs` (`IsAbandoned`, `NextTryTime`);

CREATE INDEX `IX_AbpEntityChanges_EntityChangeSetId` ON `AbpEntityChanges` (`EntityChangeSetId`);

CREATE INDEX `IX_AbpEntityChanges_EntityTypeFullName_EntityId` ON `AbpEntityChanges` (`EntityTypeFullName`, `EntityId`);

CREATE INDEX `IX_AbpEntityChangeSets_TenantId_CreationTime` ON `AbpEntityChangeSets` (`TenantId`, `CreationTime`);

CREATE INDEX `IX_AbpEntityChangeSets_TenantId_Reason` ON `AbpEntityChangeSets` (`TenantId`, `Reason`);

CREATE INDEX `IX_AbpEntityChangeSets_TenantId_UserId` ON `AbpEntityChangeSets` (`TenantId`, `UserId`);

CREATE INDEX `IX_AbpEntityPropertyChanges_EntityChangeId` ON `AbpEntityPropertyChanges` (`EntityChangeId`);

CREATE INDEX `IX_AbpFeatures_EditionId_Name` ON `AbpFeatures` (`EditionId`, `Name`);

CREATE INDEX `IX_AbpFeatures_TenantId_Name` ON `AbpFeatures` (`TenantId`, `Name`);

CREATE INDEX `IX_AbpLanguages_TenantId_Name` ON `AbpLanguages` (`TenantId`, `Name`);

CREATE INDEX `IX_AbpLanguageTexts_TenantId_Source_LanguageName_Key` ON `AbpLanguageTexts` (`TenantId`, `Source`, `LanguageName`, `Key`);

CREATE INDEX `IX_AbpNotificationSubscriptions_NotificationName_EntityTypeName~` ON `AbpNotificationSubscriptions` (`NotificationName`, `EntityTypeName`, `EntityId`, `UserId`);

CREATE INDEX `IX_AbpNotificationSubscriptions_TenantId_NotificationName_Entit~` ON `AbpNotificationSubscriptions` (`TenantId`, `NotificationName`, `EntityTypeName`, `EntityId`, `UserId`);

CREATE INDEX `IX_AbpOrganizationUnits_ParentId` ON `AbpOrganizationUnits` (`ParentId`);

CREATE INDEX `IX_AbpOrganizationUnits_TenantId_Code` ON `AbpOrganizationUnits` (`TenantId`, `Code`);

CREATE INDEX `IX_AbpPermissions_TenantId_Name` ON `AbpPermissions` (`TenantId`, `Name`);

CREATE INDEX `IX_AbpPermissions_RoleId` ON `AbpPermissions` (`RoleId`);

CREATE INDEX `IX_AbpPermissions_UserId` ON `AbpPermissions` (`UserId`);

CREATE INDEX `IX_AbpRoleClaims_RoleId` ON `AbpRoleClaims` (`RoleId`);

CREATE INDEX `IX_AbpRoleClaims_TenantId_ClaimType` ON `AbpRoleClaims` (`TenantId`, `ClaimType`);

CREATE INDEX `IX_AbpRoles_CreatorUserId` ON `AbpRoles` (`CreatorUserId`);

CREATE INDEX `IX_AbpRoles_DeleterUserId` ON `AbpRoles` (`DeleterUserId`);

CREATE INDEX `IX_AbpRoles_LastModifierUserId` ON `AbpRoles` (`LastModifierUserId`);

CREATE INDEX `IX_AbpRoles_TenantId_NormalizedName` ON `AbpRoles` (`TenantId`, `NormalizedName`);

CREATE INDEX `IX_AbpSettings_UserId` ON `AbpSettings` (`UserId`);

CREATE INDEX `IX_AbpSettings_TenantId_Name` ON `AbpSettings` (`TenantId`, `Name`);

CREATE INDEX `IX_AbpTenantNotifications_TenantId` ON `AbpTenantNotifications` (`TenantId`);

CREATE INDEX `IX_AbpTenants_CreatorUserId` ON `AbpTenants` (`CreatorUserId`);

CREATE INDEX `IX_AbpTenants_DeleterUserId` ON `AbpTenants` (`DeleterUserId`);

CREATE INDEX `IX_AbpTenants_EditionId` ON `AbpTenants` (`EditionId`);

CREATE INDEX `IX_AbpTenants_LastModifierUserId` ON `AbpTenants` (`LastModifierUserId`);

CREATE INDEX `IX_AbpTenants_TenancyName` ON `AbpTenants` (`TenancyName`);

CREATE INDEX `IX_AbpUserAccounts_EmailAddress` ON `AbpUserAccounts` (`EmailAddress`);

CREATE INDEX `IX_AbpUserAccounts_UserName` ON `AbpUserAccounts` (`UserName`);

CREATE INDEX `IX_AbpUserAccounts_TenantId_EmailAddress` ON `AbpUserAccounts` (`TenantId`, `EmailAddress`);

CREATE INDEX `IX_AbpUserAccounts_TenantId_UserId` ON `AbpUserAccounts` (`TenantId`, `UserId`);

CREATE INDEX `IX_AbpUserAccounts_TenantId_UserName` ON `AbpUserAccounts` (`TenantId`, `UserName`);

CREATE INDEX `IX_AbpUserClaims_UserId` ON `AbpUserClaims` (`UserId`);

CREATE INDEX `IX_AbpUserClaims_TenantId_ClaimType` ON `AbpUserClaims` (`TenantId`, `ClaimType`);

CREATE INDEX `IX_AbpUserLoginAttempts_UserId_TenantId` ON `AbpUserLoginAttempts` (`UserId`, `TenantId`);

CREATE INDEX `IX_AbpUserLoginAttempts_TenancyName_UserNameOrEmailAddress_Resu~` ON `AbpUserLoginAttempts` (`TenancyName`, `UserNameOrEmailAddress`, `Result`);

CREATE INDEX `IX_AbpUserLogins_UserId` ON `AbpUserLogins` (`UserId`);

CREATE INDEX `IX_AbpUserLogins_TenantId_UserId` ON `AbpUserLogins` (`TenantId`, `UserId`);

CREATE INDEX `IX_AbpUserLogins_TenantId_LoginProvider_ProviderKey` ON `AbpUserLogins` (`TenantId`, `LoginProvider`, `ProviderKey`);

CREATE INDEX `IX_AbpUserNotifications_UserId_State_CreationTime` ON `AbpUserNotifications` (`UserId`, `State`, `CreationTime`);

CREATE INDEX `IX_AbpUserOrganizationUnits_UserId` ON `AbpUserOrganizationUnits` (`UserId`);

CREATE INDEX `IX_AbpUserOrganizationUnits_TenantId_OrganizationUnitId` ON `AbpUserOrganizationUnits` (`TenantId`, `OrganizationUnitId`);

CREATE INDEX `IX_AbpUserOrganizationUnits_TenantId_UserId` ON `AbpUserOrganizationUnits` (`TenantId`, `UserId`);

CREATE INDEX `IX_AbpUserRoles_UserId` ON `AbpUserRoles` (`UserId`);

CREATE INDEX `IX_AbpUserRoles_TenantId_RoleId` ON `AbpUserRoles` (`TenantId`, `RoleId`);

CREATE INDEX `IX_AbpUserRoles_TenantId_UserId` ON `AbpUserRoles` (`TenantId`, `UserId`);

CREATE INDEX `IX_AbpUsers_CreatorUserId` ON `AbpUsers` (`CreatorUserId`);

CREATE INDEX `IX_AbpUsers_DeleterUserId` ON `AbpUsers` (`DeleterUserId`);

CREATE INDEX `IX_AbpUsers_LastModifierUserId` ON `AbpUsers` (`LastModifierUserId`);

CREATE INDEX `IX_AbpUsers_LoginInCompanyId` ON `AbpUsers` (`LoginInCompanyId`);

CREATE INDEX `IX_AbpUsers_TenantId_NormalizedEmailAddress` ON `AbpUsers` (`TenantId`, `NormalizedEmailAddress`);

CREATE INDEX `IX_AbpUsers_TenantId_NormalizedUserName` ON `AbpUsers` (`TenantId`, `NormalizedUserName`);

CREATE INDEX `IX_AbpUserTokens_UserId` ON `AbpUserTokens` (`UserId`);

CREATE INDEX `IX_AbpUserTokens_TenantId_UserId` ON `AbpUserTokens` (`TenantId`, `UserId`);

CREATE INDEX `IX_AioAppUserRole_AppId` ON `AioAppUserRole` (`AppId`);

CREATE UNIQUE INDEX `IX_AioCompany_UserId` ON `AioCompany` (`UserId`);

CREATE INDEX `IX_AioFileResource_TypeTagID` ON `AioFileResource` (`TypeTagID`);

CREATE INDEX `IX_AioForm_CategoryId` ON `AioForm` (`CategoryId`);

CREATE INDEX `IX_AioForm_ConnectionId` ON `AioForm` (`ConnectionId`);

CREATE INDEX `IX_AioForm_DlcId` ON `AioForm` (`DlcId`);

CREATE INDEX `IX_AioFormField_FormId` ON `AioFormField` (`FormId`);

CREATE INDEX `IX_AioFormField_RelaFieldId` ON `AioFormField` (`RelaFieldId`);

CREATE INDEX `IX_AioFormField_RelaTable` ON `AioFormField` (`RelaTable`);

CREATE INDEX `IX_AioFormOperate_FormId` ON `AioFormOperate` (`FormId`);

CREATE INDEX `IX_AioFormOperateUserRole_FormId` ON `AioFormOperateUserRole` (`FormId`);

CREATE INDEX `IX_AioFormOperateUserRole_OperateId` ON `AioFormOperateUserRole` (`OperateId`);

CREATE INDEX `IX_AioFormOperateUserRole_RoleId` ON `AioFormOperateUserRole` (`RoleId`);

CREATE INDEX `IX_AioFormOperateUserRole_UserId` ON `AioFormOperateUserRole` (`UserId`);

CREATE INDEX `IX_AioFormUserRole_FormId` ON `AioFormUserRole` (`FormId`);

CREATE INDEX `IX_AioFormUserRole_RoleId` ON `AioFormUserRole` (`RoleId`);

CREATE INDEX `IX_AioFormUserRole_UserId` ON `AioFormUserRole` (`UserId`);

CREATE INDEX `IX_AioFormVisibilityDetail_FormVisibilityId` ON `AioFormVisibilityDetail` (`FormVisibilityId`);

CREATE INDEX `IX_AioFormVisibilityUserRole_FormVisibilityId` ON `AioFormVisibilityUserRole` (`FormVisibilityId`);

CREATE INDEX `IX_AioFormVisibilityUserRole_RoleId` ON `AioFormVisibilityUserRole` (`RoleId`);

CREATE INDEX `IX_AioFormVisibilityUserRole_UserId` ON `AioFormVisibilityUserRole` (`UserId`);

CREATE INDEX `IX_AioMenu_AppId` ON `AioMenu` (`AppId`);

CREATE INDEX `IX_AioMenu_PId` ON `AioMenu` (`PId`);

CREATE INDEX `IX_AioMenu_ViewId` ON `AioMenu` (`ViewId`);

CREATE INDEX `IX_AioMenuUserRole_AppId` ON `AioMenuUserRole` (`AppId`);

CREATE INDEX `IX_AioMenuUserRole_MenuId` ON `AioMenuUserRole` (`MenuId`);

CREATE INDEX `IX_AioViewPart_VId` ON `AioViewPart` (`VId`);

ALTER TABLE `AbpTenants` ADD CONSTRAINT `FK_AbpTenants_AbpUsers_CreatorUserId` FOREIGN KEY (`CreatorUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpTenants` ADD CONSTRAINT `FK_AbpTenants_AbpUsers_DeleterUserId` FOREIGN KEY (`DeleterUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpTenants` ADD CONSTRAINT `FK_AbpTenants_AbpUsers_LastModifierUserId` FOREIGN KEY (`LastModifierUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpPermissions` ADD CONSTRAINT `FK_AbpPermissions_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AbpRoles` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AbpPermissions` ADD CONSTRAINT `FK_AbpPermissions_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AbpRoleClaims` ADD CONSTRAINT `FK_AbpRoleClaims_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AbpRoles` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AioFormOperateUserRole` ADD CONSTRAINT `FK_AioFormOperateUserRole_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AbpRoles` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AioFormOperateUserRole` ADD CONSTRAINT `FK_AioFormOperateUserRole_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AioFormUserRole` ADD CONSTRAINT `FK_AioFormUserRole_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AbpRoles` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AioFormUserRole` ADD CONSTRAINT `FK_AioFormUserRole_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AioFormVisibilityUserRole` ADD CONSTRAINT `FK_AioFormVisibilityUserRole_AbpRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AbpRoles` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AioFormVisibilityUserRole` ADD CONSTRAINT `FK_AioFormVisibilityUserRole_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpRoles` ADD CONSTRAINT `FK_AbpRoles_AbpUsers_CreatorUserId` FOREIGN KEY (`CreatorUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpRoles` ADD CONSTRAINT `FK_AbpRoles_AbpUsers_DeleterUserId` FOREIGN KEY (`DeleterUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpRoles` ADD CONSTRAINT `FK_AbpRoles_AbpUsers_LastModifierUserId` FOREIGN KEY (`LastModifierUserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpSettings` ADD CONSTRAINT `FK_AbpSettings_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE RESTRICT;

ALTER TABLE `AbpUserClaims` ADD CONSTRAINT `FK_AbpUserClaims_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AbpUserLogins` ADD CONSTRAINT `FK_AbpUserLogins_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AbpUserOrganizationUnits` ADD CONSTRAINT `FK_AbpUserOrganizationUnits_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AbpUserRoles` ADD CONSTRAINT `FK_AbpUserRoles_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AbpUserTokens` ADD CONSTRAINT `FK_AbpUserTokens_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

ALTER TABLE `AioCompany` ADD CONSTRAINT `FK_AioCompany_AbpUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AbpUsers` (`Id`) ON DELETE CASCADE;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20211105083714_aioservice-3-10', '2.2.6-servicing-10079');

/*
 Navicat Premium Data Transfer

 Source Server         : 测试
 Source Server Type    : MySQL
 Source Server Version : 80022
 Source Host           : 47.99.144.227:3307
 Source Schema         : yzz_v2

 Target Server Type    : MySQL
 Target Server Version : 80022
 File Encoding         : 65001

 Date: 25/08/2021 18:48:40
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for aioscreen
-- ----------------------------
DROP TABLE IF EXISTS `aioscreen`;
CREATE TABLE `aioscreen`  (
  `_id` varchar(36) CHARACTER SET utf8 COLLATE utf8_bin NOT NULL,
  `CreationTime` datetime(0) NULL DEFAULT NULL,
  `CreatorUserId` bigint(0) NULL DEFAULT NULL,
  `DeletionTime` datetime(0) NULL DEFAULT NULL,
  `DeleterUserId` bigint(0) NULL DEFAULT NULL,
  `IsDeleted` tinyint(0) NULL DEFAULT NULL,
  `ModificationTime` datetime(0) NULL DEFAULT NULL,
  `ModifierUserId` bigint(0) NULL DEFAULT NULL,
  `Name` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `Img` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  PRIMARY KEY (`_id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_bin ROW_FORMAT = Dynamic;

SET FOREIGN_KEY_CHECKS = 1;

/*
 Navicat Premium Data Transfer

 Source Server         : 测试
 Source Server Type    : MySQL
 Source Server Version : 80022
 Source Host           : 47.99.144.227:3307
 Source Schema         : yzz_v2

 Target Server Type    : MySQL
 Target Server Version : 80022
 File Encoding         : 65001

 Date: 25/08/2021 18:50:51
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for aioscreendetail
-- ----------------------------
DROP TABLE IF EXISTS `aioscreendetail`;
CREATE TABLE `aioscreendetail`  (
  `_id` varchar(36) CHARACTER SET utf8 COLLATE utf8_bin NOT NULL,
  `CreationTime` datetime(0) NULL DEFAULT NULL,
  `CreatorUserId` bigint(0) NULL DEFAULT NULL,
  `DeletionTime` datetime(0) NULL DEFAULT NULL,
  `DeleterUserId` bigint(0) NULL DEFAULT NULL,
  `IsDeleted` tinyint(0) NULL DEFAULT NULL,
  `ModificationTime` datetime(0) NULL DEFAULT NULL,
  `ModifierUserId` bigint(0) NULL DEFAULT NULL,
  `title` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `ChartId` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `X` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `Y` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `W` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `H` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `ScreenId` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `RenderSetting` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin NULL DEFAULT NULL,
  `DataSource` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin NULL DEFAULT NULL,
  `DataFocus` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin NULL DEFAULT NULL,
  PRIMARY KEY (`_id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_bin ROW_FORMAT = Dynamic;

SET FOREIGN_KEY_CHECKS = 1;


/*
 Navicat Premium Data Transfer

 Source Server         : 测试
 Source Server Type    : MySQL
 Source Server Version : 80022
 Source Host           : 47.99.144.227:3307
 Source Schema         : yzz_v2

 Target Server Type    : MySQL
 Target Server Version : 80022
 File Encoding         : 65001

 Date: 25/08/2021 18:40:08
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for aiochart
-- ----------------------------
DROP TABLE IF EXISTS `aiochart`;
CREATE TABLE `aiochart` (
  `_id` varchar(36) CHARACTER SET utf8 COLLATE utf8_bin NOT NULL,
  `CreationTime` datetime DEFAULT NULL,
  `CreatorUserId` bigint(20) DEFAULT NULL,
  `DeletionTime` datetime DEFAULT NULL,
  `DeleterUserId` bigint(20) DEFAULT NULL,
  `IsDeleted` tinyint(4) DEFAULT NULL,
  `ModificationTime` datetime DEFAULT NULL,
  `ModifierUserId` bigint(20) DEFAULT NULL,
  `Name` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `xValue` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `yValue` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `Method` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `xyReverse` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `chart` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `srcid` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `OptDefault` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `OptTpl` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `filters` longtext CHARACTER SET utf8 COLLATE utf8_bin,
  `topROW` int(11) DEFAULT NULL,
  `TriggerRenderSetting` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin DEFAULT NULL,
  `showFieldIds` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin DEFAULT NULL,
  `groupFieldIds` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin DEFAULT NULL,
  `countFieldIdDic` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin DEFAULT NULL,
  PRIMARY KEY (`_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_bin ROW_FORMAT=DYNAMIC
;

INSERT INTO `aio_lowcode`.`aiocategories` (`Id`, `Name`, `PId`, `TenantId`, `IsDeleted`, `OrderNo`, `IconFile`) VALUES ('_d1', '默认分类', 'Form', 1, b'0', 91, 'book');
INSERT INTO `aio_lowcode`.`aioformconnection` (`Id`, `Server`, `Uid`, `Pwd`, `DataBase`, `ConnectionString`, `DbType`) VALUES ('aio_lowcode', 'localhost', NULL, NULL, NULL, NULL, 1);

INSERT INTO `aio_lowcode`.`aiomenu`(`Id`, `Name`, `Icon`, `ViewType`, `ViewId`, `Path`, `PId`, `AppId`, `OrderNo`, `Target`, `Code`) VALUES ('Root', 'Root', NULL, 0, NULL, NULL, NULL, NULL, NULL, 0, '0');

INSERT INTO `aio_lowcode`.`aioform` (`Id`, `Name`, `CategoryId`, `TableName`, `Memo`, `TypeId`, `DlcId`, `PrimaryKey`, `MutiTenantEnable`, `TenantId`, `ConnectionId`, `VisibleGroup`, `VisibleUsers`, `ManagementGroup`, `ManagementUsers`, `IsDeleted`, `OrderNo`, `ViewType`, `ViewSource`) VALUES ('a2c88829-9fa4-49f6-9a2b-c8caafbb9233', '屏幕配置', '_d1', 'AioScreen', '', 'F0', NULL, '_id', b'0', 1, 'aio_lowcode', '', '5', '', '5,2', b'0', 0, '', '');
INSERT INTO `aio_lowcode`.`aioform` (`Id`, `Name`, `CategoryId`, `TableName`, `Memo`, `TypeId`, `DlcId`, `PrimaryKey`, `MutiTenantEnable`, `TenantId`, `ConnectionId`, `VisibleGroup`, `VisibleUsers`, `ManagementGroup`, `ManagementUsers`, `IsDeleted`, `OrderNo`, `ViewType`, `ViewSource`) VALUES ('dae1a99a-2b31-41a1-b6c8-13b436874d11', '屏幕明细', '_d1', 'AioScreenDetail', '', 'F0', NULL, '_id', b'0', 1, 'aio_lowcode', '', '5', '', '5,2', b'0', 0, '', '');
INSERT INTO `aio_lowcode`.`aioform` (`Id`,`Name`,`CategoryId`,`TableName`,`Memo`,`TypeId`,`DlcId`,`PrimaryKey`,`MutiTenantEnable`,`TenantId`,`ConnectionId`,`VisibleGroup`,`VisibleUsers`,`ManagementGroup`,`ManagementUsers`,`IsDeleted`,`OrderNo`,`ViewType`,`ViewSource`) VALUES ('d1f70148-650f-43e0-971e-63518c459036','图表配置','_d1','AioChart','','F0',NULL,NULL,0,1,'aio_lowcode','','5','','5,2',0,0,'','');

INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('17ad6540-8cf4-4a8f-9e29-a9e4a23b7020','d1f70148-650f-43e0-971e-63518c459036','筛选条件',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'filters',b'0',b'0',11,0,'500',null,null,b'0',b'1',b'0',null,0,10,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('23eac1cc-c5bf-49cc-b3ba-6393f1ea27c6','d1f70148-650f-43e0-971e-63518c459036','查询行数',null,'num','0',20,null,'0',null,null,null,null,null,null,'',null,'toprow',b'0',b'0',12,0,'100',null,null,b'0',b'1',b'0',null,4,3,6,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('2859e886-16b7-43c4-93c3-2e262cef2abf','d1f70148-650f-43e0-971e-63518c459036','编号',null,'txt',null,10,null,'0',null,null,null,null,null,null,'',null,'_id',b'0',b'0',1,0,'200',null,null,b'0',b'1',b'0',null,0,0,4,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('5ade7843-6be0-4fe7-b559-e312c3a5a084','d1f70148-650f-43e0-971e-63518c459036','分组字段',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'groupfieldids',b'0',b'0',15,0,'100%',null,null,b'0',b'1',b'0',null,0,14,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('658675bf-7ba5-4716-84dc-bc90ff5e05f9','d1f70148-650f-43e0-971e-63518c459036','是否反转xy',null,'txt',null,10,null,'0',null,null,null,null,null,null,'',null,'xyreverse',b'0',b'0',6,0,'100',null,null,b'0',b'1',b'0',null,6,1,4,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('65e7cf9f-3111-4983-89b1-fca3032f78a1','d1f70148-650f-43e0-971e-63518c459036','图表类型',null,'txt',null,10,null,'0',null,null,null,null,null,null,'',null,'chart',b'0',b'0',7,0,'80',null,null,b'0',b'1',b'0',null,4,2,6,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('68d2474e-69fc-4913-b87b-5ada5f3d1bc8','d1f70148-650f-43e0-971e-63518c459036','Y轴',null,'txt',null,1,null,'0',null,null,null,null,null,null,'',null,'yvalue',b'0',b'0',4,0,'300',null,null,b'0',b'1',b'0',null,3,1,3,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('6b55f59b-f49b-43da-a609-ce12186938fa','d1f70148-650f-43e0-971e-63518c459036','分析方式',null,'txt',null,10,null,'0',null,null,null,null,null,null,'',null,'method',b'0',b'0',5,0,'100',null,null,b'0',b'1',b'0',null,0,2,4,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('8273cbe1-d25f-4e2e-bc2f-3c99698fb8d9','d1f70148-650f-43e0-971e-63518c459036','计算字段查询条件',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'countfieldiddic',b'0',b'0',16,0,'100%',null,null,b'0',b'1',b'0',null,0,16,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('88521c38-05d3-4d15-a454-e5c2fc1b23cc','d1f70148-650f-43e0-971e-63518c459036','配置模板',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'opttpl',b'0',b'0',10,0,'500',null,null,b'0',b'1',b'0',null,0,8,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('951b1a56-8860-46db-8c0e-f94b0df0c646','d1f70148-650f-43e0-971e-63518c459036','X轴',null,'txt',null,1,null,'0',null,null,null,null,null,null,'',null,'xvalue',b'0',b'0',3,0,'300',null,null,b'0',b'1',b'0',null,0,1,3,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('98604d90-589b-4020-8acd-603ab2102d35','d1f70148-650f-43e0-971e-63518c459036','联动配置',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'triggerrendersetting',b'0',b'0',13,0,'100%',null,null,b'0',b'1',b'0',null,0,4,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('dc19ab34-a348-4408-aae8-14d15033085f','d1f70148-650f-43e0-971e-63518c459036','配置默认值',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'optdefault',b'0',b'0',9,0,'500',null,null,b'0',b'1',b'0',null,0,6,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('df734c41-06a3-4631-952d-a9b3e98da00b','d1f70148-650f-43e0-971e-63518c459036','名称',null,'txt',null,1,null,'0',null,null,null,null,null,null,'',null,'name',b'0',b'0',2,0,'300',null,null,b'0',b'1',b'0',null,4,0,6,1);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('ea8b3c97-025c-4d61-b4d7-1e057ea8a08b','d1f70148-650f-43e0-971e-63518c459036','查询显示字段',null,'txtArea',null,10,null,'0',null,null,null,null,null,null,'',null,'showfieldids',b'0',b'0',14,0,'100%',null,null,b'0',b'1',b'0',null,0,12,10,2);
INSERT INTO `aioformfield` (`Id`,`FormId`,`Name`,`Tip`,`Type`,`DefaultValue`,`DataType`,`Formatter`,`RelaType`,`RelaKeys`,`RelaFieldId`,`RelaTable`,`RelaTableFieldId`,`RelaPageSize`,`NameSql`,`WhereSql`,`RelaFilters`,`DataIndex`,`Required`,`IsReadOnly`,`OrderNo`,`Row`,`Width`,`Height`,`LayoutGroupName`,`IsDeleted`,`IsColumn`,`isUnique`,`DataLength`,`X`,`Y`,`W`,`H`) VALUES ('eee34b9a-3977-4ab8-9cd5-3c754e0c9e65','d1f70148-650f-43e0-971e-63518c459036','业务模型',null,'txt',null,10,null,'0',null,null,null,null,null,NULL,'',null,'srcid',b'0',b'0',8,0,'300',null,null,b'0',b'1',b'0',null,0,3,4,1);

INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('14f77c54-2608-428a-8cbb-ea32f5c81b8c', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '渲染配置', NULL, 'txtArea', NULL, 10, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'rendersetting', b'0', b'0', 8, 0, '100%', NULL, NULL, b'1', b'1', b'0', NULL, 0, 2, 10, 3);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('4d4c69fc-b8c5-4557-a2f0-f8cb29716b32', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '数据聚焦', NULL, 'txtArea', NULL, 10, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'datafocus', b'0', b'0', 10, 0, '100%', NULL, NULL, b'0', b'1', b'0', NULL, 0, 8, 10, 3);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('4e480e79-3cc6-46cc-a36b-03d574f0e8f1', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '标题', NULL, 'txt', NULL, 10, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'title', b'1', b'0', 1, 0, '300', NULL, NULL, b'0', b'1', b'0', NULL, 0, 0, 10, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('5d012dc2-22e5-44d8-afbe-6bf25531003f', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '关联触发渲染配置', NULL, 'txtArea', NULL, 10, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'triggerrendersetting', b'0', b'0', 9, 0, '100%', NULL, NULL, b'1', b'1', b'0', NULL, 0, 5, 10, 3);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('5d76741a-dbb8-4380-9fc2-fe2b3864a0c8', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '关联图表', NULL, 'qrySelect', NULL, 10, NULL, '1', NULL, NULL, 'd1f70148-650f-43e0-971e-63518c459036', NULL, NULL, 'df734c41-06a3-4631-952d-a9b3e98da00b', '', NULL, 'chartid', b'1', b'0', 7, 0, '300', NULL, NULL, b'0', b'1', b'0', NULL, 4, 1, 6, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('6ebcca57-c73b-45f6-b4f1-aaf6bc25aa0d', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '关联屏幕', NULL, 'qrySelect', NULL, 1, NULL, '1', NULL, NULL, 'a2c88829-9fa4-49f6-9a2b-c8caafbb9233', NULL, NULL, 'a36aa2d5-4108-4574-ae41-310259fad0ff', '', NULL, 'screenid', b'0', b'0', 7, 10, '300', NULL, NULL, b'0', b'1', b'0', NULL, 0, 11, 10, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('71e85534-0a0b-4b82-a2fd-fe56055d6128', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '数据源配置', NULL, 'txtArea', NULL, 10, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'datasource', b'0', b'0', 9, 0, '100%', NULL, NULL, b'0', b'1', b'0', NULL, 0, 5, 10, 3);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('9038394d-2883-4592-b783-f766a8fc473a', 'a2c88829-9fa4-49f6-9a2b-c8caafbb9233', '编号', NULL, 'txt', NULL, 1, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, '_id', b'0', b'0', 1, 0, '300', NULL, NULL, b'0', b'1', b'0', NULL, 0, 1, 9, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('95eba706-2737-46f1-a2a3-ce3af37cfc36', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', 'Y坐标', NULL, 'num', '0', 1, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'y', b'0', b'0', 4, 5, '300', NULL, NULL, b'0', b'1', b'0', NULL, 1, 1, 1, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('9e6f4ce2-e9b2-4b61-940f-4cc363420243', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '渲染配置', NULL, 'txtArea', NULL, 10, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'rendersetting', b'0', b'0', 8, 0, '100%', NULL, NULL, b'0', b'1', b'0', NULL, 0, 2, 10, 3);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('a36aa2d5-4108-4574-ae41-310259fad0ff', 'a2c88829-9fa4-49f6-9a2b-c8caafbb9233', '名称', NULL, 'txt', NULL, 1, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'name', b'0', b'0', 2, 0, '300', NULL, NULL, b'0', b'1', b'0', NULL, 0, 2, 9, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('c6a23d2c-cb83-4fe7-ba04-4ba05ae5bd65', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', 'X坐标', NULL, 'num', '0', 1, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'x', b'0', b'0', 3, 4, '300', NULL, NULL, b'0', b'1', b'0', NULL, 0, 1, 1, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('cca5675a-ebd4-494e-984b-d6822cdb26fa', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '高度', NULL, 'num', '0', 1, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'h', b'0', b'0', 6, 7, '300', NULL, NULL, b'0', b'1', b'0', NULL, 3, 1, 1, 1);
INSERT INTO `aio_lowcode`.`aioformfield` (`Id`, `FormId`, `Name`, `Tip`, `Type`, `DefaultValue`, `DataType`, `Formatter`, `RelaType`, `RelaKeys`, `RelaFieldId`, `RelaTable`, `RelaTableFieldId`, `RelaPageSize`, `NameSql`, `WhereSql`, `RelaFilters`, `DataIndex`, `Required`, `IsReadOnly`, `OrderNo`, `Row`, `Width`, `Height`, `LayoutGroupName`, `IsDeleted`, `IsColumn`, `isUnique`, `DataLength`, `X`, `Y`, `W`, `H`) VALUES ('f963327f-700f-4308-bbc4-0c31dea02cbc', 'dae1a99a-2b31-41a1-b6c8-13b436874d11', '宽度', NULL, 'num', '0', 1, NULL, '0', NULL, NULL, NULL, NULL, NULL, NULL, '', NULL, 'w', b'0', b'0', 5, 6, '300', NULL, NULL, b'0', b'1', b'0', NULL, 2, 1, 1, 1);

ALTER TABLE `AioFormOperate` MODIFY COLUMN `ApiAddress` varchar(500) NULL;

ALTER TABLE `AioFormOperate` ADD `ContentType` varchar(100) NULL;

ALTER TABLE `AioFormOperate` ADD `Headers` varchar(500) NULL;

ALTER TABLE `AioFormOperate` ADD `Method` varchar(20) NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220517095912_operate_contenttype_headers_method', '2.2.6-servicing-10079');

ALTER TABLE `AioView` ADD `EnvironmentVariables` longtext NULL;

ALTER TABLE `AioView` ADD `Schema` longtext NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220518094608_view_schema_env', '2.2.6-servicing-10079');

/*
 Navicat Premium Data Transfer

 Source Server         : 测试
 Source Server Type    : MySQL
 Source Server Version : 80022
 Source Host           : 47.99.144.227:3307
 Source Schema         : yzz_v2

 Target Server Type    : MySQL
 Target Server Version : 80022
 File Encoding         : 65001

 Date: 25/08/2021 18:40:08
*/



ALTER TABLE `AioMenu` MODIFY COLUMN `Icon` varchar(500) NULL;

ALTER TABLE `AioMenu` ADD `CreationTime` datetime(6) NOT NULL DEFAULT '0001-01-01 00:00:00.000000';

ALTER TABLE `AioMenu` ADD `CreatorUserId` bigint NULL;

ALTER TABLE `AioMenu` ADD `DeleterUserId` bigint NULL;

ALTER TABLE `AioMenu` ADD `DeletionTime` datetime(6) NULL;

ALTER TABLE `AioMenu` ADD `IsDeleted` bit NOT NULL DEFAULT FALSE;

ALTER TABLE `AioMenu` ADD `LastModificationTime` datetime(6) NULL;

ALTER TABLE `AioMenu` ADD `LastModifierUserId` bigint NULL;

ALTER TABLE `AioMenu` ADD `Type` int NOT NULL DEFAULT 0;

ALTER TABLE `AioApp` MODIFY COLUMN `Icon` varchar(500) NULL;

ALTER TABLE `AioApp` ADD `Code` varchar(50) NULL;

ALTER TABLE `AioApp` ADD `CreationTime` datetime(6) NOT NULL DEFAULT '0001-01-01 00:00:00.000000';

ALTER TABLE `AioApp` ADD `CreatorUserId` bigint NULL;

ALTER TABLE `AioApp` ADD `DeleterUserId` bigint NULL;

ALTER TABLE `AioApp` ADD `DeletionTime` datetime(6) NULL;

ALTER TABLE `AioApp` ADD `LastModificationTime` datetime(6) NULL;

ALTER TABLE `AioApp` ADD `LastModifierUserId` bigint NULL;

ALTER TABLE `AioApp` ADD `Memo` varchar(1000) NULL;

ALTER TABLE `AioApp` ADD `Version` varchar(50) NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220527083343_调整app新增page,view保留为内置的区块设置', '2.2.6-servicing-10079');




ALTER TABLE `AioMenu` ADD `PageId` varchar(36) NULL;

ALTER TABLE `AioApp` ADD `RunTime` varchar(100) NULL;

ALTER TABLE `AioApp` ADD `RunTimeConfig` varchar(1000) NULL;

CREATE TABLE `AioPage` (
    `Id` varchar(36) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `Name` varchar(50) NULL,
    `Code` varchar(50) NULL,
    `Version` varchar(50) NULL,
    `ImgUrl` varchar(500) NULL,
    `Type` int NOT NULL,
    `Render` int NOT NULL,
    `RenderConfig` longtext NULL,
    `Memo` varchar(1000) NULL,
    CONSTRAINT `PK_AioPage` PRIMARY KEY (`Id`)
);

CREATE INDEX `IX_AioMenu_PageId` ON `AioMenu` (`PageId`);

ALTER TABLE `AioMenu` ADD CONSTRAINT `FK_AioMenu_AioPage_PageId` FOREIGN KEY (`PageId`) REFERENCES `AioPage` (`Id`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220530091828_menu字段调整', '2.2.6-servicing-10079');

ALTER TABLE `AioMenu` MODIFY COLUMN `Target` int NOT NULL;

ALTER TABLE `AioMenu` ADD `TargetContainer` varchar(200) NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220530095732_修复字段类型变更', '2.2.6-servicing-10079');

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220606064159_add_pagearea', '2.2.6-servicing-10079');

CREATE TABLE `AioPageArea` (
    `Id` varchar(36) NOT NULL,
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `Name` varchar(50) NULL,
    `PageId` varchar(36) NULL,
    `Render` varchar(100) NULL,
    `RenderConfig` varchar(1000) NULL,
    `LocalRenderConfig` varchar(1000) NULL,
    `X` varchar(20) NULL,
    `Y` varchar(20) NULL,
    `W` varchar(20) NULL,
    `H` varchar(20) NULL,
    `Memo` varchar(1000) NULL,
    CONSTRAINT `PK_AioPageArea` PRIMARY KEY (`Id`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220606064847_add_pagearea2', '2.2.6-servicing-10079');


ALTER TABLE `AioPage` DROP COLUMN `Type`;

ALTER TABLE `AioPage` MODIFY COLUMN `Render` varchar(50) NULL;

ALTER TABLE `AioMenu` MODIFY COLUMN `Path` varchar(1000) NULL;
update aiomenu set OrderNo=0 where orderno is NULL;
ALTER TABLE `AioMenu` MODIFY COLUMN `OrderNo` int NOT NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220609084612_delte_page_type_change_renderFromintToSqlString', '2.2.6-servicing-10079');


ALTER TABLE `AioMenu` DROP FOREIGN KEY `FK_AioMenu_AioPage_PageId`;

ALTER TABLE `AioMenu` DROP INDEX `IX_AioMenu_PageId`;

CREATE TABLE `AioChart` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(50) NULL,
    `XValue` varchar(100) NULL,
    `YValue` varchar(100) NULL,
    `Method` varchar(50) NULL,
    `IsXYReverse` bit NOT NULL,
    `Chart` varchar(20) NULL,
    `DataSrcId` varchar(36) NULL,
    `Filters` varchar(2000) NULL,
    `TopRow` int NOT NULL,
    `Option` varchar(2000) NULL,
    `OptionTpl` varchar(2000) NULL,
    `TriggerRenderSetting` varchar(2000) NULL,
    CONSTRAINT `PK_AioChart` PRIMARY KEY (`Id`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220622015957_add_chart', '2.2.6-servicing-10079');

-- 20220622 lk

ALTER TABLE `AioChart` ADD `EachFieldMethod` varchar(1000) NULL;

ALTER TABLE `AioChart` ADD `GroupFieldIds` varchar(1000) NULL;

ALTER TABLE `AioChart` ADD `ShowFieldIds` varchar(1000) NULL;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220622060058_chart添加统计字段配置', '2.2.6-servicing-10079');

ALTER TABLE `AioMenu` ADD `PageEngineId` varchar(36) NULL;

CREATE TABLE `AioPageEngine` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(50) NULL,
    `Code` varchar(50) NULL,
    `Version` varchar(50) NULL,
    `RunTimeConfig` varchar(1000) NULL,
    `DesignTimeConfig` varchar(1000) NULL,
    `Memo` varchar(1000) NULL,
    CONSTRAINT `PK_AioPageEngine` PRIMARY KEY (`Id`)
);

CREATE INDEX `IX_AioMenu_PageEngineId` ON `AioMenu` (`PageEngineId`);

ALTER TABLE `AioMenu` ADD CONSTRAINT `FK_AioMenu_AioPageEngine_PageEngineId` FOREIGN KEY (`PageEngineId`) REFERENCES `AioPageEngine` (`Id`) ON DELETE RESTRICT;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220707061937_增加页面引擎配置表pageEngine', '2.2.6-servicing-10079');

CREATE TABLE `AioConfig` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(50) NULL,
    `Value` varchar(100) NULL,
    `Env` longtext NULL,
    `Memo` varchar(2000) NULL,
    CONSTRAINT `PK_AioConfig` PRIMARY KEY (`Id`)
);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20220811011748_add_config', '2.2.6-servicing-10079');


SET FOREIGN_KEY_CHECKS = 1;


