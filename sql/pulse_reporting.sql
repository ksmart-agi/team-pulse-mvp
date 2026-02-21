/*
Team Pulse reporting artifact (T-SQL)

Goal: demonstrate schema + reporting queries for a production DB.
No DB connection needed.

Notes on shape:
- PulseEntry is anonymous; do not store user identifiers.
- Keep CreatedAt for time-series trends.
- Comments exist but should not be returned in aggregated reporting endpoints.
*/

-- Schema
CREATE TABLE dbo.PulseCategory (
  PulseCategoryId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_PulseCategory PRIMARY KEY,
  Name NVARCHAR(100) NOT NULL,
  CreatedAt DATETIME2(3) NOT NULL CONSTRAINT DF_PulseCategory_CreatedAt DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.PulseEntry (
  PulseEntryId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_PulseEntry PRIMARY KEY,
  PulseCategoryId UNIQUEIDENTIFIER NOT NULL,
  Score TINYINT NOT NULL,
  Comment NVARCHAR(500) NULL,
  CreatedAt DATETIME2(3) NOT NULL CONSTRAINT DF_PulseEntry_CreatedAt DEFAULT SYSUTCDATETIME(),
  CONSTRAINT FK_PulseEntry_PulseCategory FOREIGN KEY (PulseCategoryId)
    REFERENCES dbo.PulseCategory(PulseCategoryId)
);

-- Data quality
ALTER TABLE dbo.PulseEntry
ADD CONSTRAINT CK_PulseEntry_Score CHECK (Score BETWEEN 1 AND 5);

/*
Query: summary structure similar to GET /api/pulse/summary

We return:
- total count
- average score (decimal)
- distribution for score 1..5
- per-category counts

Approach:
- Use conditional aggregation for the 1..5 distribution (pivoted shape).
- Use a separate query for category counts (or join/JSON aggregate if desired).
*/

-- 1) Overall totals + score distribution
SELECT
  COUNT(1) AS [count],
  CAST(AVG(CAST(Score AS DECIMAL(3,2))) AS DECIMAL(3,2)) AS averageScore,
  SUM(CASE WHEN Score = 1 THEN 1 ELSE 0 END) AS score_1,
  SUM(CASE WHEN Score = 2 THEN 1 ELSE 0 END) AS score_2,
  SUM(CASE WHEN Score = 3 THEN 1 ELSE 0 END) AS score_3,
  SUM(CASE WHEN Score = 4 THEN 1 ELSE 0 END) AS score_4,
  SUM(CASE WHEN Score = 5 THEN 1 ELSE 0 END) AS score_5
FROM dbo.PulseEntry;

-- 2) Counts by category
SELECT
  c.PulseCategoryId AS id,
  c.Name AS name,
  COUNT(e.PulseEntryId) AS [count]
FROM dbo.PulseCategory c
LEFT JOIN dbo.PulseEntry e ON e.PulseCategoryId = c.PulseCategoryId
GROUP BY c.PulseCategoryId, c.Name
ORDER BY c.Name;
