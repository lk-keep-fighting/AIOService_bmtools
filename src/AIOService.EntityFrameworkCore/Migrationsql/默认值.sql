INSERT INTO `aiomenu` (`Id`, `Name`, `Icon`, `ViewId`, `Path`, `PId`, `AppId`, `OrderNo`, `Target`, `Code`) VALUES ('Root', 'Root', NULL,  NULL, NULL, NULL, NULL, 0, 0, '0');
INSERT INTO `aiocategories` (`Id`, `Name`, `PId`, `TenantId`, `IsDeleted`, `OrderNo`, `IconFile`) VALUES ('_d1', '默认分类', 'Form', 1, b'0', 91, 'book');
INSERT INTO `aioformconnection` (`Id`, `Server`, `Uid`, `Pwd`, `DataBase`, `ConnectionString`, `DbType`) VALUES ('aio_lowcode', 'localhost', NULL, NULL, NULL, NULL, 1);
INSERT INTO `aiopageengine` (`Id`, `Name`, `Code`, `Version`, `RunTimeConfig`, `DesignTimeConfig`, `Memo`) VALUES ('aioScreen', 'aio自定义界面', NULL, NULL, NULL, NULL, NULL);
INSERT INTO `aioconfig` (`Id`, `Name`, `Value`, `Env`, `Memo`) VALUES ('login-page', '登录界面自定义', null, NULL, NULL);