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
