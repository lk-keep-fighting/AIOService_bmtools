-- 新增字段明确定义sublist功能
ALTER TABLE `AioFormField` ADD `SubFormDataFilter` longtext NULL;

ALTER TABLE `AioFormField` ADD `SubFormFieldId` varchar(36) NULL;

ALTER TABLE `AioFormField` ADD `SubFormId` varchar(36) NULL;