-- =============================================================
-- Author:LAPTOP-Q7J76683\kaiming yu      
-- Create date: 2020-12-15 16:23 
-- Description: .net 新LIS系统接口规划：1.数据来源类。2.检验结果来源类。3.未检的体检项目结果来源类。4.未检的项目实体类。5.体检人员的明细项目类。6.明细项目对照类
-- =============================================================  

--体检LIS未小结人员体检号
IF EXISTS
(
    SELECT *
    FROM sys.views AS v
    WHERE v.name = 'v_GetMedicalInformation'
)
    DROP VIEW v_GetMedicalInformation;
GO
CREATE VIEW v_GetMedicalInformation
AS
SELECT DISTINCT
       TJBH
FROM TJ_TJXJ
    JOIN TJ_KSDM
        ON TJ_TJXJ.KSBM = TJ_KSDM.KSBM
WHERE JGLY = 1
      AND KSLX = 2
      AND
      (
          JSBZ = '0'
          OR JSBZ IS NULL
          OR XJYS IS NULL
      );
GO
 
 

--SELECT * FROM dbo.TJ_JYJGB AS tj
--SELECT *FROM dbo.TJ_JBQK AS tj WHERE tj.TJBH='201710190002'
-----体检记录明细表
--SELECT * FROM  dbo.TJ_TJJLMXB AS tt WHERE tt.TJBH='201710190002'
--SELECT * FROM  dbo.TJ_TJXJ AS tt WHERE tt.TJBH='201710190002'
--SELECT * FROM  dbo.TJ_SUGGESTION AS ts WHERE  ts.JBBH='720001'
--SELECT  tt.TJZT FROM  dbo.TJ_TJDJB AS tt WHERE tt.TJBH='201710190002'

--SELECT * FROM dbo.TJ_PICTRUE   WHERE  TJBH='201710190002'

--DELETE FROM TJ_PICTRUE WHERE  TJBH='201710190002'

--SELECT * FROM  dbo.TJ_PACSTP AS tp WHERE tp.TJBH='201710190002' 

--UPDATE TJ_PICTRUE SET ZHXMBH='0743' WHERE TPID='323096'

--SELECT * FROM  dbo.LIS_JYXM AS lj WHERE lj.TJXMBH='060318'
--SELECT * FROM dbo.TJ_PACSJGB AS tp WHERE  TJBH='201710190002'

--UPDATE  TJ_PACSJGB SET TPLJ='http://localhost/123.pdf'  WHERE  TJBH='201710190002' AND XMBH='0743'
--UPDATE  TJ_PACSJGB SET TPLJ='http://localhost/333.jpg;http://localhost/444.jpg'  WHERE  TJBH='201710190002' AND XMBH='2380'


-- =============================================
-- Author:LAPTOP-Q7J76683\YU      
-- Create date: 2021-1-7 15:15 
-- Description: 根据体检号检索出未小结的检验组合项目 
-- =============================================
IF EXISTS
(
    SELECT *
    FROM sys.views AS v
    WHERE v.name = 'v_GetProjectInformation'
)
    DROP VIEW v_GetProjectInformation;
GO
CREATE VIEW v_GetProjectInformation
AS
SELECT DISTINCT
       tt.KSBM,
       tt.TJBH,
       tk.JGLY,
       tt.ZHBH,
       tx.XMMC
FROM dbo.TJ_TJXJ AS tt
    JOIN dbo.TJ_KSDM AS tk
        ON tk.KSBM = tt.KSBM
    JOIN dbo.TJ_XMDM AS tx
        ON (
               tt.KSBM = tx.KSBM
               AND tt.ZHBH = tx.XMBH
           )
WHERE
    --(TJ_TJXJ.KSBM = TJ_KSDM.KSBM)
    --(tt.TJBH = '201710190002') AND
    (tk.JGLY = '1')
    AND tx.SFZH = 1
    AND
    (
        tt.JSBZ IS NULL
        OR tt.JSBZ = '0'
        OR RTRIM(tt.JSBZ) = ''
    );
GO



SELECT *
FROM dbo.v_GetProjectInformation AS vgpi
WHERE vgpi.TJBH = '201710190002';
--UPDATE dbo.TJ_PACSJGB SET TJBH='201710190002' WHERE TJBH='202001210031'AND XMBH='2380'

--SELECT   SUBSTRING(CONVERT(VARCHAR(100),'2020111610:22:33',126),1,4)+'-'+SUBSTRING(CONVERT(VARCHAR(100),'2020111610:22:33',126),5,2)+'-'+SUBSTRING(CONVERT(VARCHAR(100),'2020111610:22:33',126),7,2)+' '+SUBSTRING(CONVERT(VARCHAR(100),'2020111610:22:33',126),9,100);

--0743,0757
-- =============================================
-- Author:LAPTOP-Q7J76683\YU      
-- Create date: 2021-1-7 15:15 
-- Description: pacs未完成人员体检未小结人员体检号 
-- =============================================
IF EXISTS
(
    SELECT *
    FROM sys.views AS v
    WHERE v.name = 'v_GetPacsMedicalInformation'
)
    DROP VIEW v_GetPacsMedicalInformation;
GO
CREATE VIEW v_GetPacsMedicalInformation
AS
SELECT DISTINCT
       TJBH
FROM TJ_TJXJ
    JOIN TJ_KSDM
        ON TJ_TJXJ.KSBM = TJ_KSDM.KSBM
WHERE JGLY IN ( 2, 3, 4 )
      AND KSLX = 3
      AND
      (
          JSBZ = '0'
          OR JSBZ IS NULL
          OR XJYS IS NULL
      );
GO

-- =============================================
-- Author:LAPTOP-Q7J76683\YU      
-- Create date: 2021-1-7 15:15 
-- Description: 根据体检号检索出未小结的PACS组合项目
-- =============================================
IF EXISTS
(
    SELECT *
    FROM sys.views AS v
    WHERE v.name = 'v_GetPacsProjectInformation'
)
    DROP VIEW v_GetPacsProjectInformation;
GO
CREATE VIEW v_GetPacsProjectInformation
AS
SELECT DISTINCT
       tt.KSBM,
       tt.TJBH,
       tk.JGLY,
       tt.ZHBH,
       tx.XMMC
FROM dbo.TJ_TJXJ AS tt
    JOIN dbo.TJ_KSDM AS tk
        ON tk.KSBM = tt.KSBM
    JOIN dbo.TJ_XMDM AS tx
        ON (
               tt.KSBM = tx.KSBM
               AND tt.ZHBH = tx.XMBH
           )
WHERE
    --(TJ_TJXJ.KSBM = TJ_KSDM.KSBM)
    --(tt.TJBH = '201710190002') AND
    (tk.JGLY IN ( 2, 3, 4 ))
    AND tx.SFZH = 1
    AND
    (
        tt.JSBZ IS NULL
        OR tt.JSBZ = '0'
        OR RTRIM(tt.JSBZ) = ''
    );
GO