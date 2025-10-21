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
