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
    `Icon` varchar(500) NULL,
    `RunTime` varchar(100) NULL,
    `RunTimeConfig` varchar(1000) NULL,
    `OrderNo` int NOT NULL,
    `Memo` varchar(1000) NULL,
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
    `GroupFieldIds` varchar(1000) NULL,
    `ShowFieldIds` varchar(1000) NULL,
    `EachFieldMethod` varchar(1000) NULL,
    `TopRow` int NOT NULL,
    `Option` varchar(2000) NULL,
    `OptionTpl` varchar(2000) NULL,
    `TriggerRenderSetting` varchar(2000) NULL,
    CONSTRAINT `PK_AioChart` PRIMARY KEY (`Id`)
);

CREATE TABLE `AioConfig` (
    `Id` varchar(36) NOT NULL,
    `Name` varchar(50) NULL,
    `Value` varchar(100) NULL,
    `Env` longtext NULL,
    `Memo` varchar(2000) NULL,
    CONSTRAINT `PK_AioConfig` PRIMARY KEY (`Id`)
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
    `Render` varchar(50) NULL,
    `RenderConfig` longtext NULL,
    `Memo` varchar(1000) NULL,
    CONSTRAINT `PK_AioPage` PRIMARY KEY (`Id`)
);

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
    `Schema` longtext NULL,
    `EnvironmentVariables` longtext NULL,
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
    `PrimaryKey` varchar(50) NULL,
    `ConnectionId` varchar(36) NULL,
    `VisibleGroup` longtext NULL,
    `VisibleUsers` longtext NULL,
    `ManagementGroup` longtext NULL,
    `ManagementUsers` longtext NULL,
    `IsDeleted` bit NOT NULL,
    `OrderNo` int NOT NULL,
    `ViewType` longtext NULL,
    `ViewSource` longtext NULL,
    `InheritFormId` varchar(36) NULL,
    CONSTRAINT `PK_AioForm` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioForm_AioCategories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `AioCategories` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioForm_AioFormConnection_ConnectionId` FOREIGN KEY (`ConnectionId`) REFERENCES `AioFormConnection` (`Id`) ON DELETE RESTRICT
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
    `RelaFormId` varchar(36) NULL,
    `RelaNameFieldIds` longtext NULL,
    `SubFormId` varchar(36) NULL,
    `SubFormFieldId` varchar(36) NULL,
    `SubFormDataFilter` longtext NULL,
    `RelaFormFieldId` varchar(36) NULL,
    `RelaPageSize` int NULL,
    `WhereSql` longtext NULL,
    `RelaFilters` longtext NULL,
    `DataIndex` varchar(100) NULL,
    `Required` bit NOT NULL,
    `RegExp` varchar(100) NULL,
    `RegExpErrorMsg` varchar(50) NULL,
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
    `InheritFieldId` varchar(36) NULL,
    `IsOverride` bit NULL,
    `Decimal` int NULL,
    `Mapping` varchar(50) NULL,
    `StoreDataType` varchar(20) NULL,
    `UIConfig` longtext NULL,
    CONSTRAINT `PK_AioFormField` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_AioFormField_AioForm_FormId` FOREIGN KEY (`FormId`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioFormField_AioFormField_RelaFieldId` FOREIGN KEY (`RelaFieldId`) REFERENCES `AioFormField` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_AioFormField_AioForm_RelaFormId` FOREIGN KEY (`RelaFormId`) REFERENCES `AioForm` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `AioFormOperate` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `Name` varchar(50) NULL,
    `FormId` varchar(36) NOT NULL,
    `Code` varchar(36) NULL,
    `TypeId` varchar(20) NULL,
    `Headers` varchar(500) NULL,
    `ContentType` varchar(100) NULL,
    `Method` varchar(20) NULL,
    `ApiAddress` varchar(500) NULL,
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
    `CreationTime` datetime(6) NOT NULL,
    `CreatorUserId` bigint NULL,
    `LastModificationTime` datetime(6) NULL,
    `LastModifierUserId` bigint NULL,
    `IsDeleted` bit NOT NULL,
    `DeleterUserId` bigint NULL,
    `DeletionTime` datetime(6) NULL,
    `Name` varchar(20) NULL,
    `Icon` varchar(500) NULL,
    `Type` int NOT NULL,
    `ViewId` varchar(36) NULL,
    `PageId` varchar(36) NULL,
    `Path` varchar(1000) NULL,
    `PId` varchar(36) NULL,
    `AppId` varchar(36) NULL,
    `OrderNo` int NOT NULL,
    `Target` int NOT NULL,
    `TargetContainer` varchar(200) NULL,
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

CREATE INDEX `IX_AioFormField_FormId` ON `AioFormField` (`FormId`);

CREATE INDEX `IX_AioFormField_RelaFieldId` ON `AioFormField` (`RelaFieldId`);

CREATE INDEX `IX_AioFormField_RelaFormId` ON `AioFormField` (`RelaFormId`);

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
VALUES ('20221222085310_init_0_4_0_1', '2.2.6-servicing-10079');

INSERT INTO `aiomenu` (`Id`, `Name`,CreationTime,IsDeleted,type, `Icon`, `ViewId`, `Path`, `PId`, `AppId`, `OrderNo`, `Target`, `Code`) VALUES ('Root', 'Root',NOW(),false, 0,NULL,  NULL, NULL, NULL, NULL, 0, 0, '0');
INSERT INTO `aiocategories` (`Id`, `Name`, `PId`, `TenantId`, `IsDeleted`, `OrderNo`, `IconFile`) VALUES ('_d1', '默认分类', 'Form', 1, b'0', 91, 'book');
INSERT INTO `aioformconnection` (`Id`, `Server`, `Uid`, `Pwd`, `DataBase`, `ConnectionString`, `DbType`) VALUES ('aio_lowcode', 'localhost', NULL, NULL, NULL, NULL, 1);
INSERT INTO `aiopageengine` (`Id`, `Name`, `Code`, `Version`, `RunTimeConfig`, `DesignTimeConfig`, `Memo`) VALUES ('aioScreen', 'aio自定义界面', NULL, NULL, NULL, NULL, NULL);
INSERT INTO `aioconfig` (`Id`, `Name`, `Value`, `Env`, `Memo`) VALUES ('login-page', '登录界面自定义', null, NULL, NULL);