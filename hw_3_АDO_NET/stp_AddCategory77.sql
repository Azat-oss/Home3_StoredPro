USE [internet_shop]
GO

/****** Object:  StoredProcedure [dbo].[stp_AddCategory77]    Script Date: 24.08.2025 14:03:05 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[stp_AddCategory77]
	@Id INT,
    @Name VARCHAR(100),
    @Description VARCHAR(255),
    @add_date date
	--@CustomerID int output
	
AS
BEGIN
	SET NOCOUNT ON;
	INSERT INTO [dbo].[categories2]
           ([Name]
           ,[Description]
           ,[add_date])
          
     VALUES
           (@Name,
           @Description,
           @add_date) 
           
Return SCOPE_IDENTITY();
--SET @CustomerID=SCOPE_IDENTITY();
END
GO


