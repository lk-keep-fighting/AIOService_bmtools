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
CREATE TABLE `aiochart`  (
  `_id` varchar(36) CHARACTER SET utf8 COLLATE utf8_bin NOT NULL,
  `CreationTime` datetime(0) NULL DEFAULT NULL,
  `CreatorUserId` bigint(0) NULL DEFAULT NULL,
  `DeletionTime` datetime(0) NULL DEFAULT NULL,
  `DeleterUserId` bigint(0) NULL DEFAULT NULL,
  `IsDeleted` tinyint(0) NULL DEFAULT NULL,
  `ModificationTime` datetime(0) NULL DEFAULT NULL,
  `ModifierUserId` bigint(0) NULL DEFAULT NULL,
  `Name` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `xValue` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `yValue` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `Method` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `xyReverse` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `chart` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `srcid` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `OptDefault` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `OptTpl` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `filters` longtext CHARACTER SET utf8 COLLATE utf8_bin NULL,
  `topROW` int(0) NULL DEFAULT NULL,
  `TriggerRenderSetting` varchar(500) CHARACTER SET utf8 COLLATE utf8_bin NULL DEFAULT NULL,
  PRIMARY KEY (`_id`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8 COLLATE = utf8_bin ROW_FORMAT = Dynamic;

SET FOREIGN_KEY_CHECKS = 1;
