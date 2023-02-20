USE [NiyojakProdDB]
GO
SET ANSI_NULLS ON
GO

ALTER FUNCTION [dbo].[spilt](@STRING NVARCHAR(MAX), @DELIMITER CHAR(1))       
RETURNS @TEMPTABLE TABLE (ITEMS NVARCHAR(MAX))       
AS       
BEGIN      
    DECLARE @IDX INT       
    DECLARE @SLICE NVARCHAR(4000)       

    SELECT @IDX = 1       
        IF LEN(@STRING)<1 OR @STRING IS NULL  RETURN       

    WHILE @IDX!= 0       
    BEGIN       
        SET @IDX = CHARINDEX(@DELIMITER,@STRING)       
        IF @IDX!=0
            SET @SLICE = LEFT(@STRING,@IDX - 1)       
        ELSE       
            SET @SLICE = @STRING       

        IF(LEN(@SLICE)>0)  
            INSERT INTO @TEMPTABLE(ITEMS) VALUES(@SLICE)       

        SET @STRING = RIGHT(@STRING,LEN(@STRING) - @IDX)       
        IF LEN(@STRING) = 0 BREAK       
    END   
RETURN 
END;
GO

SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Error Log
-- ======================================================
ALTER PROCEDURE [dbo].[spLogError]
	 @I_UserID INT = NULL,
	 @I_SpName NVARCHAR(200) = NULL,
	 @I_ErCode NVARCHAR(10) = NULL,
	 @I_ErMsg NVARCHAR(MAX) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO Errorlog
	(
		UserID,
		ErrorProcedure,
		ErrorMessage,
		ErrorCode 
    )
	VALUES
	(
		@I_UserID,
        @I_SpName,
        @I_ErMsg,
		@I_ErCode
    );
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Application Error Log
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveApplicationErrorLog]
	 @I_UserID INT =NULL
	,@I_ExceptionType  NVARCHAR(MAX) =NULL
	,@I_InnerException NVARCHAR(MAX) =NULL
	,@I_PageName NVARCHAR(200) =NULL
	,@I_StackTrace NVARCHAR(MAX) =NULL
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO ApplicationErrorLog
	( 
		UserID
		,ExceptionType
		,InnerException
		,PageName
		,StackTrace
	)
	VALUES
	(
		@I_UserID
		,@I_ExceptionType
		,@I_InnerException
		,@I_PageName
		,@I_StackTrace
	);	
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For Getting User Manager
-- ======================================================
ALTER PROCEDURE [dbo].[spGetUserManager]
	 @I_UserManagerID INT=NULL
	,@I_UserID INT=NULL
	,@I_ManagerID INT=NULL
	,@I_FromDate DATE=NULL
	,@I_ToDate DATE=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	 SELECT
		UserManager.UserManagerID 
		,UserManager.UserID
		,CONCAT(usr.Name,'(',usr.UserName,')') AS UserName 
		,UserManager.ManagerID
		,CONCAT(manager.Name,'(',manager.UserName,')') AS ManagerName
		,UserManager.FromDate 
		,UserManager.ToDate
		,UserManager.Comment
		,UserManager.IsActive
	FROM
		UserManager WITH(NOLOCK)
		INNER JOIN UserMaster usr WITH(NOLOCK) ON usr.UserID=UserManager.UserID AND usr.IsActive=1 
        AND UserManager.PraantID = @I_PraantID
		INNER JOIN UserMaster manager WITH(NOLOCK) ON manager.UserID=UserManager.ManagerID AND manager.IsActive=1
	WHERE (UserManager.UserManagerID= @I_UserManagerID OR @I_UserManagerID IS NULL)
		AND (UserManager.UserID=@I_UserID OR @I_UserID IS NULL)
		AND (UserManager.ManagerID=@I_ManagerID OR @I_ManagerID IS NULL)
		AND (UserManager.FromDate>=@I_FromDate OR @I_FromDate IS NULL)
		AND (UserManager.ToDate<=@I_ToDate OR @I_ToDate IS NULL OR UserManager.ToDate IS NULL)
		AND (UserManager.IsActive=@I_IsActive OR @I_IsActive IS NULL);
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving User Manager
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveUserManager]
	@I_UserManagerID INT =NULL
    ,@I_CurUserID INT=NULL
    ,@I_ManagerID INT=NULL
    ,@I_FromDate DATE=NULL
    ,@I_ToDate DATE=NULL
    ,@I_Comment NVARCHAR(50)=NULL
    ,@I_IsActive BIT=NULL
	,@I_UserID INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	
	DECLARE @I_Error NVARCHAR(100);

	SET @I_Error = (SELECT FORMAT(GETDATE(),'dd/MM/yyyy') FROM UserManager um1 WITH(NOLOCK) 
          INNER JOIN UserManager um2 WITH(NOLOCK) ON um1.UserManagerID!=um2.UserManagerID AND um1.UserID=um2.UserID 
          AND um1.UserID = @I_CurUserID AND um1.FromDate<=um2.FromDate 
          WHERE um1.IsActive=1 AND um2.IsActive=1 AND ISNULL(um1.ToDate,'')='' AND @I_IsActive=1
						AND um1.PraantID = @I_PraantID AND um2.PraantID = @I_PraantID);

		IF ISNULL(@I_Error,'')!='' 
		BEGIN	
            SET @I_Error = CONCAT('Please enter To Date for From Date "',@I_Error,'"');
			SELECT @I_Error MSG
			RETURN
		END

		IF EXISTS(SELECT 1 FROM UserManager um1 WITH(NOLOCK) 
		INNER JOIN UserManager um2 WITH(NOLOCK) ON um2.UserManagerID!=um1.UserManagerID AND um1.UserID=um2.UserID 
                    AND um1.UserID = @I_CurUserID
					WHERE um1.IsActive=1 AND um2.IsActive=1 AND @I_IsActive=1
					AND um1.PraantID = @I_PraantID AND um2.PraantID = @I_PraantID
						AND (
								(um1.FromDate BETWEEN um2.FromDate AND um2.ToDate)
								OR (um1.ToDate BETWEEN um2.FromDate AND um2.ToDate)
								OR (um2.FromDate BETWEEN um1.FromDate AND um1.ToDate)
								OR (ISNULL(um1.ToDate,'')='' AND um1.FromDate BETWEEN um2.FromDate AND um2.ToDate)
								OR (ISNULL(um2.ToDate,'')='' AND um2.FromDate BETWEEN um1.FromDate AND um1.ToDate)
							)	
				) 
		BEGIN
           SELECT 'Dates Overlapping' MSG
			RETURN
		END

	IF(@I_UserManagerID > 0) 
	BEGIN
		UPDATE UserManager
		SET
			UserManager.FromDate		=	@I_FromDate
			,UserManager.ToDate			=	@I_ToDate
			,UserManager.Comment		=	@I_Comment
			,UserManager.IsActive		=	@I_IsActive
			,UserManager.ModifiedDate	=	GETDATE()
		WHERE
			UserManager.UserManagerID=@I_UserManagerID 
			AND UserManager.PraantID = @I_PraantID;
	END
	ELSE
	BEGIN
		INSERT INTO
		UserManager
		(
			UserID
			,ManagerID
			,FromDate
			,ToDate
			,Comment
			,PraantID
		)
		VALUES(
			@I_CurUserID
			,@I_ManagerID
			,@I_FromDate
			,@I_ToDate
			,@I_Comment
			,@I_PraantID);
	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For validating User
-- ======================================================
ALTER PROCEDURE [dbo].[spValidateUser]
	@I_UserName NVARCHAR(50)=NULL
	,@I_Password NVARCHAR(50)=NULL
    ,@I_PraantCode NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @I_PraantID INT

		IF NOT EXISTS(SELECT 1 FROM PraantMaster WITH(NOLOCK) WHERE PraantCode=@I_PraantCode)
		BEGIN
			SELECT 'Invalid Praant' MSG
			RETURN
		END
		ELSE
		BEGIN
			SET @I_PraantID = (SELECT PraantID FROM PraantMaster WITH(NOLOCK) WHERE PraantCode=@I_PraantCode);
		END

		IF NOT EXISTS(SELECT 1 FROM UserMaster WITH(NOLOCK) WHERE UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID) 
		BEGIN
			SELECT 'Invalid UserName' MSG
			RETURN
		END

		IF EXISTS(SELECT 1 FROM UserMaster WITH(NOLOCK) WHERE UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID AND ISNULL(IsActive,0)=0) 
		BEGIN
			SELECT 'User Account is Inactive' MSG
			RETURN
		END

		IF EXISTS(SELECT 1 FROM UserMaster WITH(NOLOCK) WHERE UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID AND ISNULL(IsLocked,0)=1)
		BEGIN
			SELECT 'User Account is Locked' MSG
			RETURN
		END

		DECLARE @I_AdminRoleID INT,@I_UserID INT
		SET @I_AdminRoleID = (Select RoleID From RoleMaster WITH(NOLOCK) Where RoleName = 'Admin');
		SET @I_UserID = (SELECT UserID FROM UserMaster WITH(NOLOCK) WHERE UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID);
		IF EXISTS(SELECT 1 FROM UserRole WITH(NOLOCK) WHERE UserID = @I_UserID) -- AND RoleID = @I_AdminRoleID) 
		BEGIN
			IF @I_Password!='' AND NOT EXISTS(SELECT 1 FROM UserMaster WITH(NOLOCK) WHERE UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID AND Password=@I_Password) 
			BEGIN
				SELECT 'Invalid Password' MSG
				RETURN
			END
		END
		ELSE
		BEGIN
			IF @I_Password!='' AND NOT EXISTS(
				Select * FROM UserMaster WITH(NOLOCK) 
					INNER JOIN SwayamsevakMaster WITH(NOLOCK) on SwayamsevakMaster.MobileNumber = UserMaster.UserName 
					INNER JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID = SwayamsevakMaster.SwayamsevakID
				WHERE UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID AND Password=@I_Password) 
			BEGIN
				SELECT 'Invalid Password / Insufficient Privileges' MSG
				RETURN
			END
		END


	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For Get User Login
-- ======================================================
ALTER PROCEDURE [dbo].[spGetUserForLogin]
	@I_UserName NVARCHAR(50)=NULL
	,@I_PraantID INT=NULL 	
AS
BEGIN
	SET NOCOUNT ON;
	SELECT
		UserMaster.UserID
		,UserMaster.UserName
		,UserMaster.Name
		,PraantMaster.PraantName
		,'Soft-IQ' AS CopyRightName
		,PraantMaster.LogoFilePath
		,STUFF((SELECT ',' + CONVERT(NVARCHAR,UserRole.RoleID)
				FROM UserRole WITH(NOLOCK) 
				WHERE UserRole.UserID=UserMaster.UserID AND UserRole.IsActive=1 AND UserRole.PraantID = @I_PraantID
				ORDER BY UserRole.RoleID					
		FOR XML PATH('')), 1, 1, '') AS RoleIDs
		,STUFF((SELECT ','+ RoleMaster.RoleName
				FROM UserRole WITH(NOLOCK) 	
				INNER JOIN RoleMaster WITH(NOLOCK) ON RoleMaster.RoleID=UserRole.RoleID			
				WHERE UserRole.UserID=UserMaster.UserID AND UserRole.IsActive=1 AND UserRole.PraantID = @I_PraantID
				ORDER BY UserRole.RoleID
		FOR XML PATH('')), 1, 1, '') AS Roles
	FROM
		UserMaster 
		LEFT JOIN PraantMaster ON UserMaster.PraantID = PraantMaster.PraantID
	WHERE
		UserMaster.UserName=@I_UserName AND UserMaster.PraantID = @I_PraantID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Changing Password
-- ======================================================
ALTER PROCEDURE [dbo].[spChangePassword]
	@I_UserID INT=NULL
	,@I_Password NVARCHAR(50)=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	

	DECLARE @I_UserPasswordHistoryID INT;
    DECLARE @I_UniquePasswordCount INT;
	DECLARE @I_PasswordExpiryDayCount INT;

	SET @I_PasswordExpiryDayCount = (Select ISNULL(PasswordExpiryDayCount,90) From PraantMaster WITH(NOLOCK) WHERE PraantID = @I_PraantID);
    SET @I_UniquePasswordCount = (Select ISNULL(UniquePasswordCount,3) From PraantMaster WITH(NOLOCK) WHERE PraantID = @I_PraantID);

	IF OBJECT_ID(N'tempdb..#TmpPasswordHistory') IS NOT NULL
	BEGIN
		DROP TABLE #TmpPasswordHistory
	END

	SELECT TOP 3 * INTO #TmpPasswordHistory FROM UserPasswordHistory WITH(NOLOCK) WHERE UserID=@I_UserID 
		ORDER BY UserPasswordHistoryID DESC ;

	IF EXISTS(SELECT 1 FROM #TmpPasswordHistory WHERE UserID=@I_UserID AND Password = @I_Password) 
	BEGIN
	   SELECT 'The same password was used earlier please enter different Password' MSG
			RETURN
	END

	INSERT INTO
			UserPasswordHistory
			(
				UserID
				,Password
                ,PraantID
			)
		SELECT
			@I_UserID
			,UserMaster.Password
            ,@I_PraantID
		FROM
			UserMaster 
		WHERE
			UserMaster.UserID=@I_UserID;
            
		UPDATE 
			UserMaster
		SET
			Password			=	@I_Password
			,PasswordExpiryDate	=	DATEADD(DAY,@I_PasswordExpiryDayCount,GETDATE())
			,ModifiedDate		=	GETDATE()
		WHERE
			UserID=@I_UserID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For saving user details
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveUser]
	@I_UserID INT = NULL
	,@I_UserName NVARCHAR(50) = NULL
	,@I_Name NVARCHAR(50) = NULL
	,@I_IsLocked BIT = NULL
	,@I_IsActive BIT  = NULL
	,@I_CreatedUserID INT	 = NULL
    ,@I_PraantID INT = NULL
	,@I_NewUserID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	
	DECLARE @I_PasswordExpiryDayCount INT;
	
	 IF EXISTS(SELECT 1 FROM UserMaster WITH(NOLOCK) WHERE UserName=@I_UserName AND UserID!=@I_UserID AND PraantID = @I_PraantID) 
	 BEGIN
	   SELECT 'UserName already exists' MSG
	   RETURN
	END

	SET @I_PasswordExpiryDayCount = (Select PasswordExpiryDayCount From PraantMaster WITH(NOLOCK) WHERE PraantID = @I_PraantID);

	IF (@I_UserID=0) 
	BEGIN
		INSERT INTO UserMaster
			(
				UserName
				,Password
				,Name	
				,IsLocked
				,PasswordExpiryDate
                ,PraantID
			)
			VALUES
			(
				@I_UserName
				,'abcd'
				,@I_Name
				,ISNULL(@I_IsLocked,0)				
				,DATEADD(day,@I_PasswordExpiryDayCount,GETDATE())
                ,@I_PraantID
			);
			SET @I_NewUserID = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
			UPDATE
				UserMaster
			SET	
				Name			=	@I_Name
				,IsLocked		=	ISNULL(@I_NewUserID,IsLocked)				
				,IsActive		=	@I_IsActive
				,ModifiedDate	=	GETDATE()
			WHERE
				UserMaster.UserID=@I_UserID;			
			SET @I_NewUserID=@I_UserID;
	END 
	

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For Populate Menu for User
-- ======================================================
ALTER PROCEDURE [dbo].[spPopulateMenusByUser]
	@I_UserID INT=NULL 
	,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	WITH CTEPagesAccessibleByUser AS
	(
		SELECT 
			MenuMaster.MenuID
			,ISNULL(MenuMaster.ParentMenuID,0) AS ParentMenuID
		FROM RolePage WITH(NOLOCK) 
		INNER JOIN MenuMaster  WITH(NOLOCK) ON MenuMaster.PageID=RolePage.PageID AND MenuMaster.PraantID = @I_PraantID
		INNER JOIN UserRole WITH(NOLOCK) ON UserRole.RoleID = RolePage.RoleID  
		WHERE UserRole.UserID = @I_UserID  
			AND MenuMaster.IsActive = 1 
			AND RolePage.IsActive=1
			AND UserRole.IsActive=1

		UNION ALL

		SELECT 
			MenuMaster.MenuID
			,ISNULL(MenuMaster.ParentMenuID,0) AS ParentMenuID
		FROM MenuMaster WITH(NOLOCK) 
			INNER JOIN CTEPagesAccessibleByUser ON CTEPagesAccessibleByUser.ParentMenuID = MenuMaster.MenuID 
			AND MenuMaster.PraantID = @I_PraantID
		WHERE MenuMaster.IsActive=1
	),
	CTEMenus AS	
	(
	  SELECT DISTINCT * FROM CTEPagesAccessibleByUser
	)
	,CTEAccessibleMenus AS
	(
	  SELECT DISTINCT
			CTEMenus.*
			,ISNULL(MenuMaster.DisplayOrder,0) AS DisplayOrder
			,MenuMaster.MenuName AS MenuName
			,PageMaster.PageID
			,PageMaster.PageName
			,ISNULL(PageMaster.PageURL,'javascript:void(0);') AS PageURL
			,PageMaster.RouteURL
			,PageMaster.SiteMapPath AS SiteMapPath
		FROM CTEMenus
			INNER JOIN MenuMaster ON MenuMaster.MenuID = CTEMenus.MenuID  AND MenuMaster.PraantID = @I_PraantID
			LEFT JOIN PageMaster ON PageMaster.PageID = MenuMaster.PageID
			LEFT JOIN RolePage ON RolePage.PageID = PageMaster.PageID 
			LEFT JOIN UserRole ON UserRole.RoleID = RolePage.RoleID AND UserRole.UserID=@I_UserID AND UserRole.IsActive=1
	)
	,CTEAccessiblePagesWithoutMenu AS
	(
			SELECT 
			0 AS MenuID
			,0 AS ParentMenuID
			,0 AS DisplayOrder
			,'' AS MenuName
			,RolePage.PageID
			,PageMaster.PageName
			,PageMaster.PageURL
			,PageMaster.RouteURL
			,PageMaster.SiteMapPath
		FROM RolePage WITH(NOLOCK) 
			INNER JOIN PageMaster  WITH(NOLOCK) ON PageMaster.PageID=RolePage.PageID  
			INNER JOIN UserRole WITH(NOLOCK) ON UserRole.RoleID = RolePage.RoleID  
		WHERE UserRole.UserID=@I_UserID AND UserRole.IsActive=1
			AND NOT EXISTS(SELECT 1 FROM CTEAccessibleMenus WHERE CTEAccessibleMenus.PageID=RolePage.PageID)
			AND RolePage.IsActive=1
	)
			
			
	SELECT * FROM CTEAccessibleMenus
	UNION ALL 
	SELECT * FROM CTEAccessiblePagesWithoutMenu
	ORDER BY ParentMenuID,DisplayOrder;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For getting STatic Data
-- ======================================================
ALTER PROCEDURE [dbo].[spGetStatics]
	@I_StaticID INT=NULL
	,@I_EntityType NVARCHAR(50)=NULL 
	,@I_Code NVARCHAR(50)=NULL 
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 IF @I_Code = '' 
	 BEGIN
        SET @I_Code = NULL;
     END 
    
    SELECT
		StaticID
		,EntityType
		,Code
		,CodeForDisplay
		,DisplaySequence
		,IsActive
	FROM StaticMaster WITH(NOLOCK) 
	WHERE (StaticID=@I_StaticID OR @I_StaticID IS NULL)
		AND PraantID = @I_PraantID
		AND (EntityType=@I_EntityType OR @I_EntityType IS NULL)
		AND (Code=@I_Code OR @I_Code IS NULL)
		AND (IsActive=@I_IsActive OR @I_IsActive IS NULL)
	ORDER BY EntityType, DisplaySequence;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For getting Role of User
-- ======================================================
ALTER PROCEDURE [dbo].[spGetRole]
	@I_RoleID INT=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	SELECT
		RoleMaster.RoleID
		,RoleMaster.RoleName
		,RoleMaster.Description
		,RoleMaster.IsActive
		,STUFF((SELECT ','+ PageMaster.PageName
				FROM 
					RolePage 
					INNER JOIN PageMaster  ON PageMaster.PageID=RolePage.PageID
				WHERE 
					RolePage.RoleID=RoleMaster.RoleID
					AND RolePage.IsActive=1
					AND PageMaster.IsActive=1
		 FOR XML PATH('')), 1, 1, '') AS Pages
	FROM
		RoleMaster WITH(NOLOCK) 
	WHERE (RoleMaster.RoleID=@I_RoleID OR @I_RoleID IS NULL)
		AND (RoleMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
        AND (RoleMaster.PraantId = @I_PraantID OR @I_PraantID IS NULL);
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For getting Role Page of User
-- ======================================================
ALTER PROCEDURE [dbo].[spGetRolePage]
	@I_RoleID INT=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT
		ISNULL(ModuleMaster.ModuleID,0) AS ModuleID
		,ModuleMaster.ModuleName
		,ISNULL(PageMaster.PageID,0) AS PageID
		,PageMaster.PageName
		,ISNULL(RolePage.RolePageID,0) AS RolePageID 
		,ISNULL(RolePage.IsActive,0) AS IsRolePageActive
		,RoleMaster.RoleID
		,RoleMaster.RoleName
		,RoleMaster.Description
		,RoleMaster.IsActive
	FROM RoleMaster WITH(NOLOCK) 
		LEFT JOIN ModuleMaster WITH(NOLOCK) ON 1=1 AND ModuleMaster.IsActive=1
		LEFT JOIN PageMaster WITH(NOLOCK) ON ModuleMaster.ModuleID=PageMaster.ModuleID AND PageMaster.IsActive=1
		LEFT JOIN RolePage WITH(NOLOCK) ON RolePage.RoleID=RoleMaster.RoleID AND RolePage.PageID=PageMaster.PageID AND RolePage.IsActive=1
	WHERE RoleMaster.RoleID=@I_RoleID AND RoleMaster.PraantID = @I_PraantID
	ORDER BY
		ModuleMaster.ModuleName,PageMaster.PageName;
END
GO

ALTER FUNCTION [dbo].[Split](@String NVARCHAR(MAX), @Delimiter char(1))       
returns @temptable TABLE (items NVARCHAR(MAX))       
as       
begin      
    declare @idx int       
    declare @slice NVARCHAR(4000)       

    select @idx = 1       
        if len(@String)<1 or @String is null  return       

    while @idx!= 0       
    begin       
        set @idx = charindex(@Delimiter,@String)       
        if @idx!=0       
            set @slice = left(@String,@idx - 1)       
        else       
            set @slice = @String       

        if(len(@slice)>0)
            insert into @temptable(Items) values(@slice)       

        set @String = right(@String,len(@String) - @idx)       
        if len(@String) = 0 break       
    end   
return 
end;
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For saving Role
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveRole]
	@I_RoleID INT = NULL
	,@I_RoleName NVARCHAR(50)= NULL
	,@I_Description NVARCHAR(100)= NULL
	,@I_IsActive BIT= NULL
	,@I_RolePageIDs NVARCHAR(4000)= NULL
	,@I_PageIDs NVARCHAR(4000)= NULL
	,@I_UserID INT = NULL
    ,@I_PraantID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	
	CREATE TABLE #TmpRole(Id INT NOT NULL IDENTITY(1,1) PRIMARY KEY,Val INT);
	CREATE TABLE #TmpPage(Id INT NOT NULL IDENTITY(1,1) PRIMARY KEY,Val INT);
    CREATE TABLE #TmpRolePage(RolePageID INT,PageID INT);
	
	 IF(@I_RolePageIDs!='' AND @I_PageIDs!='') 
	 BEGIN
		insert into #TmpRole (Val) select items from dbo.Split(@I_RolePageIDs,',')

		insert into #TmpPage (Val) select items from dbo.Split(@I_PageIDs,',')
    END

	IF EXISTS(SELECT 1 FROM RoleMaster WITH(NOLOCK) WHERE RoleMaster.RoleID!=@I_RoleID AND RoleMaster.IsActive=1 
				AND @I_IsActive=1 AND LOWER(RoleMaster.RoleName)=LOWER(@I_RoleName) AND PraantID = @I_PraantID) 
	BEGIN
		SELECT 'Role already exists' MSG
		RETURN
	END 

	IF @I_RoleID=0 
	BEGIN 
		INSERT INTO	
		RoleMaster
		(
			RoleName
			,Description
			,PraantID
		)
		VALUES
		(
			@I_RoleName
			,@I_Description
			,@I_PraantID
		);
		SET @I_RoleID = SCOPE_IDENTITY()
	END
    ELSE
	BEGIN
		UPDATE
			RoleMaster
		SET
			RoleName		=	@I_RoleName
			,Description	=	@I_Description
			,IsActive		=	@I_IsActive
			,ModifiedDate	=	GETDATE()
		WHERE
			RoleMaster.RoleID=@I_RoleID;
    END

	INSERT INTO #TmpRolePage
	(
		RolePageID
		,PageID
	) 
	SELECT 			
		#TmpRole.Val
		,#TmpPage.Val
	FROM 			
		#TmpRole
		INNER JOIN #TmpPage ON #TmpRole.ID=#TmpPage.ID;	

	UPDATE
		RolePage
	SET
		IsActive		=	0
		,ModifiedDate	=	GETDATE()
	WHERE RolePage.RoleID=@I_RoleID	
		AND RolePage.IsActive=1
		AND  NOT EXISTS (SELECT 1 FROM #TmpRolePage where RolePage.RolePageID = #TmpRolePage.RolePageID 
        AND RolePage.PageID = #TmpRolePage.PageID);
	
   	UPDATE RolePage
	SET
		IsActive		=	1
		,ModifiedDate	=	GETDATE()
	FROM RolePage
	INNER JOIN #TmpRolePage on RolePage.RolePageID = #TmpRolePage.RolePageID 
	WHERE  RolePage.IsActive=0 AND  #TmpRolePage.RolePageID!=0;

	UPDATE UserPage
	SET
		UserPage.IsActive		=	0
		,UserPage.ModifiedDate	=	GETDATE()
	FROM UserPage
		INNER JOIN UserRole on UserPage.UserID = UserRole.UserID 
		INNER JOIN RolePage ON RolePage.RoleID=UserRole.RoleID
	WHERE UserRole.RoleID=@I_RoleID
		AND UserPage.PageID=RolePage.PageID AND UserPage.PraantID = @I_PraantID
		AND UserPage.PageID NOT IN (SELECT PageID FROM #TmpRolePage)
		AND UserPage.PageID NOT IN (
			SELECT RolePage.PageID FROM RolePage 
            INNER JOIN UserRole ON UserRole.RoleID=RolePage.RoleID AND RolePage.RoleID = @I_RoleID
            WHERE UserRole.UserID=UserPage.UserID AND RolePage.IsActive=1 AND UserRole.IsActive=1
            )
		AND UserPage.IsActive=1;

	UPDATE UserPage
	SET
		UserPage.IsActive		=	1
		,UserPage.ModifiedDate	=	GETDATE()
	FROM UserPage
		INNER JOIN #TmpRolePage ON #TmpRolePage.PageID=UserPage.PageID
		INNER JOIN RolePage ON RolePage.RolePageID=#TmpRolePage.RolePageID
		INNER JOIN UserRole ON UserRole.RoleID=RolePage.RoleID
	WHERE UserPage.UserID=UserRole.UserID AND UserRole.RoleID = @I_RoleID
		AND UserRole.PraantID = @I_PraantID
		AND UserPage.PageID=#TmpRolePage.PageID 
		AND UserPage.IsActive=0;

	 Select * INTO #TEMP from RolePage where RolePage.RoleID = @I_RoleID 
		AND EXISTS(SELECT 1 from #TmpRolePage where #TmpRolePage.RolePageID=0)  

	INSERT INTO UserPage
	(
		UserID
		,PageID
        ,PraantID
	)
	SELECT
		UserRole.UserID
		,#TEMP.PageID
        ,@I_PraantID
	FROM
		#TEMP
        INNER JOIN RolePage ON RolePage.RolePageID=#TEMP.RolePageID
		INNER JOIN UserRole ON UserRole.RoleID=RolePage.RoleID
	WHERE
		NOT EXISTS(SELECT 1 FROM UserPage WHERE UserPage.UserID=UserRole.UserID AND UserPage.PageID=#TEMP.PageID);

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Updating Bookmark
-- ======================================================
ALTER PROCEDURE [dbo].[spUpdateBookmarked]
	@I_UserID INT =NULL
	,@I_PageID INT=NULL
	,@I_IsBookmarked BIT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	
		UPDATE UserPage SET 
				IsBookmarked=@I_IsBookmarked
		WHERE PageID=@I_PageID AND UserID=@I_UserID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For getting User Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetUsers]
	@I_UserID INT=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT
		UserMaster.UserID 
		,UserMaster.UserName 
		,UserMaster.Name 
		,CONCAT(UserMaster.Name,' (',UserMaster.UserName,')') AS FullNameWithUsername
		,PraantMaster.PraantName AS PraantName
		,'Soft-IQ' AS CopyrightName
		,PraantMaster.LogoFilePath AS LogoFilePath
		,manager.UserID AS ManagerID
		,REPLACE(CONCAT(manager.Name,'(',manager.UserName,')'),'()','') AS Manager
		,UserMaster.IsLocked
		,UserMaster.PasswordExpiryDate
		,UserMaster.IsActive
	FROM
		UserMaster  WITH(NOLOCK) 
        LEFT JOIN PraantMaster WITH(NOLOCK) ON UserMaster.PraantID = PraantMaster.PraantID
		LEFT JOIN UserManager  WITH(NOLOCK) ON UserManager.UserID=UserMaster.UserID 
        AND (GETDATE() BETWEEN UserManager.FromDate AND UserManager.ToDate) OR (ISNULL(UserManager.ToDate,'')='' AND UserManager.FromDate<=GETDATE()) 
        AND UserManager.IsActive=1
		LEFT JOIN UserMaster manager  ON manager.UserID=UserManager.ManagerID
	WHERE (UserMaster.UserID=@I_UserID OR @I_UserID IS NULL)		
		AND (UserMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
        AND (UserMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For getting User Details for Grid
-- ======================================================
ALTER PROCEDURE [dbo].[spGetUsersForGrid]
	@I_UserID INT=NULL
	,@I_ManagerID INT=NULL
	,@I_IsLocked BIT=NULL
	,@I_IsActive BIT=NULL
	,@I_PageNo INT=NULL
	,@I_PageSize INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	WITH CTE AS
	(
	 SELECT
			UserMaster.UserID
			,UserMaster.UserName
			,UserMaster.Name
			,UserMaster.Name AS FullName
			,CONCAT(UserMaster.Name,' (',UserMaster.UserName,')') AS FullNameWithUserName		
			,REPLACE(CONCAT(manager.Name,' (',manager.UserName,')'),'()','') AS Manager
			,UserMaster.IsLocked
			,UserMaster.IsActive
		FROM
			UserMaster WITH(NOLOCK) 
			LEFT JOIN UserManager  WITH(NOLOCK) ON UserManager.UserID=UserMaster.UserID AND ((GETDATE() BETWEEN UserManager.FromDate AND UserManager.ToDate) OR (ISNULL(UserManager.ToDate,'')='' AND UserManager.FromDate<=GETDATE())) AND UserManager.IsActive=1
			LEFT JOIN UserMaster manager WITH(NOLOCK) ON manager.UserID=UserManager.ManagerID
		WHERE (UserMaster.UserID=@I_UserID OR @I_UserID IS NULL)					
			AND (UserManager.ManagerID=@I_ManagerID OR @I_ManagerID IS NULL)
			AND (UserMaster.IsLocked=@I_IsLocked OR @I_IsLocked IS NULL)
			AND (UserMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (UserMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
	)
	,CTECount AS
	(
		SELECT COUNT(*) AS TotalRows FROM CTE
	)
	SELECT CTE.*
		,CTECount.TotalRows
	FROM CTE INNER JOIN CTECount ON 1=1
	ORDER BY UserID
	OFFSET (((@I_PageNo * @I_PageSize) - @I_PageSize)) ROWS
	FETCH NEXT @I_PageSize ROWS ONLY

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For getting User for AutoComplete 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAutocompleteUsers]
	@I_PrefixText NVARCHAR(50)=NULL
	,@I_Count INT=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	SELECT TOP (ISNULL(@I_COUNT,50))
		UserMaster.UserID
		,CONCAT(UserMaster.Name,' (',UserMaster.UserName,')') AS UserName
	FROM UserMaster WITH(NOLOCK) 
	WHERE (CONCAT(UserMaster.Name,' ',UserMaster.UserName) LIKE Concat(@I_PrefixText,'%')
		OR UserMaster.Name LIKE Concat(@I_PrefixText,'%')	
		OR UserMaster.UserName LIKE Concat(@I_PrefixText,'%'))
		AND (UserMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
		AND (UserMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
	ORDER BY 
		UserMaster.Name,UserMaster.UserName

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For populating Managers data
-- ======================================================
ALTER PROCEDURE [dbo].[spPopulateManagers]
	@I_IsActive BIT=NULL,
	@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT DISTINCT
		UserManager.ManagerID
		,UserMaster.Name AS ManagerName
	FROM  
		UserManager WITH(NOLOCK) 
		INNER JOIN UserMaster WITH(NOLOCK) ON UserMaster.UserID=UserManager.ManagerID
	WHERE (UserMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
    AND (UserMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For checking if Username Exists
-- ======================================================
ALTER PROCEDURE [dbo].[spCheckUsername]
	@I_Username NVARCHAR(50)=NULL,
	@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	  SELECT	
		1
	FROM
		UserMaster WITH(NOLOCK) 
	WHERE
		UserMaster.UserName=@I_Username
		AND UserMaster.IsActive=1
        AND (UserMaster.PraantID = @I_PraantID OR @I_PraantID IS NULL)

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For fetching user role
-- ======================================================
ALTER PROCEDURE [dbo].[spGetUserRole]
	@I_UserRoleID INT=NULL
	,@I_UserID INT=NULL
	,@I_RoleID INT=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT
		UserRole.UserRoleID
		,UserRole.UserID
		,UserRole.RoleID 
		,UserRole.IsActive
		,STUFF((SELECT ','+ PageMaster.PageName
				FROM 
					RolePage WITH(NOLOCK) 
					INNER JOIN PageMaster WITH(NOLOCK) ON PageMaster.PageID=RolePage.PageID
				WHERE 
					RolePage.RoleID=UserRole.RoleID
					AND RolePage.IsActive=1
					AND PageMaster.IsActive=1 
					FOR XML PATH('')), 1, 1, '') AS Pages
	FROM
		UserRole WITH(NOLOCK) 	
	WHERE (UserRole.UserRoleID=@I_UserRoleID OR @I_UserRoleID IS NULL)
		AND (UserRole.UserID=@I_UserID OR @I_UserID IS NULL)
		AND (UserRole.RoleID=@I_RoleID OR @I_RoleID IS NULL)
		AND (UserRole.IsActive=@I_IsActive OR @I_IsActive IS NULL)
        AND (UserRole.PraantID=@I_PraantID OR @I_PraantID IS NULL)

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving User Role
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveUserRole]
	 @I_UserRoleID INT=NULL
    ,@I_CurUserId INT=NULL
    ,@I_RoleID INT=NULL
    ,@I_IsActive BIT=NULL
    ,@I_UserID INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	
		IF(@I_UserRoleID > 0) 
		BEGIN
			UPDATE UserRole
			SET
				 UserRole.IsActive 		=	@I_IsActive
				,UserRole.ModifiedDate	=	GETDATE()
			WHERE
				UserRole.UserRoleID = @I_UserRoleID AND UserRole.PraantID = @I_PraantID;
     
			UPDATE
				UserPage
			SET
				UserPage.IsActive		=	@I_IsActive
				,UserPage.ModifiedDate	=	GETDATE()
			From UserPage
				INNER JOIN RolePage ON RolePage.PageID= UserPage.PageID AND RolePage.RoleID = @I_RoleID
			WHERE
				UserPage.UserID=@I_CurUserId
				AND UserPage.PageID=RolePage.PageID
				AND RolePage.IsActive=1 AND UserPage.PraantID = @I_PraantID
				AND (UserPage.PageID NOT IN (
				SELECT RolePage.PageID FROM RolePage  
				INNER JOIN UserRole  ON UserRole.RoleID=RolePage.RoleID 
				WHERE UserRole.UserID=UserPage.UserID 
				AND RolePage.IsActive=1 AND UserRole.IsActive=1) OR @I_IsActive=1);
	END
	ELSE
	BEGIN
		INSERT INTO
		UserRole
		(
			UserID
			,RoleID
			,PraantID
		)
		VALUES
        (
			@I_CurUserId
			,@I_RoleID
			,@I_PraantID
		);
		
	
		IF EXISTS(SELECT 1 
					FROM UserRole U1 WITH(NOLOCK) 
					INNER JOIN UserRole U2 WITH(NOLOCK) ON U1.UserID=U2.UserID 
					AND U1.RoleID=U2.RoleID 
					AND U1.UserRoleID!=U2.UserRoleID
				)
		BEGIN
				SELECT 'Role already assigned' MSG
				RETURN	
		END
    
		INSERT INTO UserPage
		(
			UserID
			,PageID
			,PraantID
		)
		SELECT
			@I_CurUserId
			,RolePage.PageID
			,@I_PraantID
		FROM
			 RolePage  WITH(NOLOCK) 
		WHERE
			RolePage.RoleID=@I_RoleID			
			AND RolePage.IsActive=1
			AND NOT EXISTS(SELECT 1 FROM UserPage WHERE UserID=@I_CurUserId AND PageID=RolePage.PageID);
	END  
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	For fetching user page
-- ======================================================
ALTER PROCEDURE [dbo].[spGetUserPage]
	@I_UserPageID INT=NULL
	,@I_UserID INT=NULL 
	,@I_ModuleID INT=NULL
	,@I_PageID INT=NULL
	,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT
		UserPage.UserPageID
		,UserPage.UserID
		,ModuleMaster.ModuleID
		,ModuleMaster.ModuleName 
		,UserPage.PageID
		,PageMaster.PageName
		,CONCAT(PageMaster.PageName,' (',PageMaster.PageURL,')') AS PageNameWithURL 
		,ISNULL(UserPage.ViewEnabled,0) AS ViewEnabled 
		,ISNULL(UserPage.AddEnabled,0) AS AddEnabled
		,ISNULL(UserPage.EditEnabled,0) AS EditEnabled
		,ISNULL(UserPage.PrintEnabled,0) AS PrintEnabled
		,ISNULL(UserPage.ExportEnabled,0) AS ExportEnabled
		,ISNULL(UserPage.IsBookmarked,0) AS IsBookmarked
		,UserPage.IsActive		
	FROM
		UserPage WITH(NOLOCK) 
		INNER JOIN PageMaster WITH(NOLOCK) ON PageMaster.PageID=UserPage.PageID
		INNER JOIN ModuleMaster WITH(NOLOCK) ON ModuleMaster.ModuleID=PageMaster.ModuleID
	WHERE (UserPage.UserPageID=@I_UserPageID OR @I_UserPageID IS NULL)
		AND (UserPage.UserID=@I_UserID OR @I_UserID IS NULL)
        AND (UserPage.PraantID=@I_PraantID OR @I_PraantID IS NULL)
		AND (PageMaster.ModuleID=@I_ModuleID OR @I_ModuleID IS NULL)
		AND (UserPage.PageID=@I_PageID OR @I_PageID IS NULL)
		AND (UserPage.IsActive=@I_IsActive OR @I_IsActive IS NULL)
		AND PageMaster.IsActive=1
		AND ModuleMaster.IsActive=1
	ORDER BY
		ModuleMaster.ModuleName,PageMaster.PageName

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Session Data
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSessionSetup]
	@I_UserName NVARCHAR (50)=NULL,
	@I_PraantCode NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @I_PraantID INT
	SET @I_PraantID = (SELECT PraantID from PraantMaster WITH(NOLOCK) WHere PraantCode = @I_PraantCode);

	SELECT
		UserMaster.UserID
        ,UserMaster.PraantID
		,UserMaster.UserName 
		,UserMaster.Name
		,UserMaster.IsFirstLogin
		,UserMaster.PasswordExpiryDate
		,PraantMaster.PraantName AS PraantName
		,PraantMaster.PraantCode AS PraantCode
		,'Soft-IQ' AS CopyrightName
		,PraantMaster.LogoFilePath AS LogoFilePath
		,STUFF((SELECT ',' + CONVERT(NVARCHAR,UserRole.RoleID)
				FROM UserRole WITH(NOLOCK) 			
				WHERE UserRole.UserID=UserMaster.UserID AND UserRole.IsActive=1
				ORDER BY UserRole.RoleID
				FOR XML PATH('')), 1, 1, '')  AS RoleIDs
		,STUFF((SELECT ',' + RoleMaster.RoleName
				FROM UserRole WITH(NOLOCK) 
					INNER JOIN RoleMaster WITH(NOLOCK) ON RoleMaster.RoleID=UserRole.RoleID			
				WHERE UserRole.UserID=UserMaster.UserID AND UserRole.IsActive=1
				ORDER BY UserRole.RoleID
				FOR XML PATH('')), 1, 1, '') AS Roles
		,PraantMaster.Culture AS Culture
        ,ISNULL(SwayamsevakDaayitva.DaayitvaGeoUnitID,0) AS DaayitvaGeoUnitID
        ,ISNULL(LevelMaster.LevelName,'') AS DaayitvaLevelName
        ,ISNULL(GeoUnitMaster.GeoUnitName,'') AS DaayitvaGeoUnitName
	FROM
		UserMaster WITH(NOLOCK) 
		LEFT JOIN PraantMaster WITH(NOLOCK) ON UserMaster.PraantID = PraantMaster.PraantID
        LEFT JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.MobileNumber = UserMaster.UserName
        LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID = SwayamsevakMaster.SwayamsevakID
        AND SwayamsevakDaayitva.IsCurrent=1
        LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID = SwayamsevakDaayitva.DaayitvaGeoUnitID
        LEFT JOIN LevelMaster WITH(NOLOCK) ON GeoUnitMaster.LevelID = LevelMaster.LevelID
	WHERE
		UserMaster.UserName=@I_UserName
        AND UserMaster.PraantID = @I_PraantID

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Module Master
-- ======================================================
ALTER PROCEDURE [dbo].[spPopulateModuleMaster]
	@I_IsActive BIT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT DISTINCT
		ModuleMaster.ModuleID
		,ModuleMaster.ModuleName
		,ModuleMaster.Description 
	FROM ModuleMaster WITH(NOLOCK) 
	WHERE (ModuleMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
	ORDER BY ModuleName;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Resetting Password
-- ======================================================
ALTER PROCEDURE [dbo].[spResetPassword]
	@I_UserID INT=NULL
	,@I_ResetByUserID INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		INSERT INTO
			UserPasswordHistory
			(
				UserID
				,Password
                ,PraantID
			)
		SELECT
			@I_UserID
			,UserMaster.Password
            ,@I_PraantID
		FROM
			UserMaster 
		WHERE
			UserMaster.UserID=@I_UserID
            AND 'abcd'!=UserMaster.Password	;
            
		UPDATE 
			UserMaster
		SET
			Password			=	'abcd'
			,IsFirstLogin		=	1
            ,IsLocked			=   0
			,PasswordExpiryDate	=	GETDATE()
			,ModifiedDate		=	GETDATE()
		WHERE
			UserID=@I_UserID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Unlocking USer	
-- ======================================================
ALTER PROCEDURE [dbo].[spUnlockUser]
	@I_UserID INT=NULL
	,@I_UnlockedByUserID INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		UPDATE
			UserMaster
		SET						
			IsLocked			=	0
			,ModifiedDate		=	GETDATE()		
		WHERE
			UserMaster.UserID=@I_UserID 
            AND (UserMaster.PraantID =  @I_PraantID OR @I_PraantID IS NULL);		
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Page Master
-- ======================================================
ALTER PROCEDURE [dbo].[spGetPage]
	 @I_PageID INT=NULL
	,@I_PageName NVARCHAR(50)=NULL
	,@I_RouteURL NVARCHAR(50)=NULL
	,@I_PageURL NVARCHAR(500)=NULL
	,@I_IsActive BIT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT 
		PageMaster.*
	FROM
		PageMaster WITH(NOLOCK) 
	WHERE
		(PageMaster.PageID=@I_PageID OR @I_PageID IS NULL)
		AND (PageMaster.PageName=@I_PageName OR @I_PageName IS NULL)
		AND (PageMaster.RouteURL=@I_RouteURL OR @I_RouteURL IS NULL)
		AND (PageMaster.PageURL=@I_PageURL OR @I_PageURL IS NULL)
		AND (PageMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
	ORDER BY 
		PageMaster.PageName;

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Praant Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetPraantDetails]
	 @I_PraantID INT=NULL
	,@I_IsActive BIT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT 
		PraantMaster.*
	FROM
		PraantMaster WITH(NOLOCK) 
	WHERE
		(PraantMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL);

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Updating Praant Details
-- ======================================================
ALTER PROCEDURE [dbo].[spUpdatePraantDetails]
	@I_PraantID INT=NULL
	,@I_UniquePasswordCount INT=NULL
    ,@I_PasswordExpiryDayCount INT=NULL
	,@I_Culture NVARCHAR(10)=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		UPDATE
			PraantMaster
		SET						
			UniquePasswordCount			=	@I_UniquePasswordCount
			,PasswordExpiryDayCount		=	@I_PasswordExpiryDayCount	
			,Culture					=	@I_Culture	
		WHERE
			PraantID=@I_PraantID ;		
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Levels for Auto Complete
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoLevelsForAutoComplete]
	@I_SearchText NVARCHAR(100)=NULL
    ,@I_Count INT=NULL
    ,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL 
AS
BEGIN
	SET NOCOUNT ON;
	 SELECT TOP(ISNULL(@I_Count,50))
		LevelMaster.LevelID
		,LevelMaster.LevelName 
	FROM LevelMaster WITH(NOLOCK) 
	WHERE (LevelMaster.LevelName LIKE CONCAT('%', @I_SearchText ,'%') OR @I_SearchText IS NULL)
		AND (LevelMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
        AND (LevelMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
	ORDER BY LevelMaster.LevelName

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Levels for GRID
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoLevelsForGrid]
	@I_LevelID INT=NULL
	,@I_LevelName NVARCHAR(50)=NULL
	,@I_IsActive BIT=NULL
	,@I_PageNo INT=NULL
    ,@I_PageSize INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	WITH CTE AS
	(
		SELECT 
			LevelMaster.LevelID
			,LevelMaster.PraantID
			,LevelMaster.LevelName
            ,LevelMaster.Hierarchy
			,LevelMaster.IsActive
		FROM LevelMaster  WITH(NOLOCK) 
		WHERE (LevelMaster.LevelID = @I_LevelID OR @I_LevelID IS NULL)
			AND (LevelMaster.LevelName = @I_LevelName OR @I_LevelName IS NULL)
			AND (LevelMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (LevelMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
	)
	,CTECount AS
	(
		SELECT COUNT(*) AS TotalRows FROM CTE
	)
	SELECT CTE.*
		,CTECount.TotalRows
	FROM CTE INNER JOIN CTECount ON 1=1
	ORDER BY LevelID
	OFFSET (((@I_PageNo * @I_PageSize) - @I_PageSize)) ROWS
	FETCH NEXT @I_PageSize ROWS ONLY

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Levels Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoLevelDetails]
	@I_LevelID INT=NULL,
	@I_IsActive BIT=NULL,
    @I_Type NVARCHAR(10)=NULL,
    @I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	SELECT 
		LevelMaster.*,
        Concat(LevelMaster.LevelID,'~',LevelMaster.Hierarchy) AS LevelIDAndHierarchy
	FROM LevelMaster  WITH(NOLOCK) 
	WHERE (LevelMaster.LevelID = @I_LevelID OR @I_LevelID IS NULL)
		AND (LevelMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
        AND LevelMaster.Hierarchy < IIF(@I_Type='GeoUnit', (Select Hierarchy FROM LevelMaster WHERE LevelName = 'Akhil Bhaaratiya'),20)
		AND (LevelMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL);

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Level Master
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveGeoLevel]
	@I_LevelID INT=NULL
	,@I_LevelName NVARCHAR(50)=NULL
	,@I_Hierarchy INT=NULL
    ,@I_IsActive BIT=NULL
    ,@I_UserID INT=NULL
    ,@I_PraantID INT=NULL
    ,@I_NewLevelID  INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	IF EXISTS(SELECT 1 FROM LevelMaster WITH(NOLOCK) WHERE LevelName = @I_LevelName AND LevelID != @I_LevelID 
    AND PraantID = @I_PraantID AND IsActive = 1) 
	BEGIN
		SELECT  'Level already exists' MSG
		RETURN
	END
	
    SET @I_NewLevelID = @I_LevelID;
    
	IF (@I_NewLevelID = 0) 
	BEGIN
		INSERT INTO	
			LevelMaster
			(
				LevelName
				,Hierarchy
                ,IsActive
				,PraantID
                ,ModifiedBy
				,ModifiedDate
			)
			VALUES
			(
				 @I_LevelName
				,@I_Hierarchy
                ,1
				,@I_PraantID
                ,@I_UserID
				,GETDATE()
			);
	  SET @I_NewLevelID  = SCOPE_IDENTITY()
	END
	ELSE
	BEGIN
		UPDATE LevelMaster
		SET 
			LevelName		= @I_LevelName
			,Hierarchy		= @I_Hierarchy
			,IsActive		= @I_IsActive
			,ModifiedBy		= @I_UserID
			,ModifiedDate	= GETDATE()
        WHERE 
			LevelID = @I_LevelID;
            
        SET @I_NewLevelID = @I_LevelID;
    END		
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Deactivate Level Master
-- ======================================================
ALTER PROCEDURE [dbo].[spDeactivateGeoLevels]
	@I_LevelID INT =NULL,
	@I_UserID INT =NULL,
	@I_PraantID INT =NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	UPDATE LevelMaster
    SET 
		IsActive = 0 
        ,ModifiedBy =	@I_UserID
        ,ModifiedDate = GETDATE()
    WHERE LevelID = @I_LevelID AND PraantID = @I_PraantID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Daayitva for GRID
-- ======================================================
ALTER PROCEDURE [dbo].[spGetDaayitvaMasterForGrid]
	@I_DaayitvaID INT=NULL
    ,@I_DaayitvaForID INT=NULL
	,@I_DaayitvaName NVARCHAR(50)=NULL
	,@I_IsActive BIT=NULL
	,@I_PageNo INT=NULL
    ,@I_PageSize INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	WITH CTE AS
	(
		SELECT 
			DaayitvaMaster.DaayitvaID
			,DaayitvaMaster.PraantID
			,DaayitvaMaster.DaayitvaName
            ,DaayitvaMaster.DaayitvaForID
            ,StaticMaster.CodeForDisplay
            ,DaayitvaMaster.IsPravaasiDaayitva
            ,DaayitvaMaster.IsActive
		FROM DaayitvaMaster  WITH(NOLOCK) 
			LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID = DaayitvaMaster.DaayitvaForID
		WHERE (DaayitvaMaster.DaayitvaID = @I_DaayitvaID OR @I_DaayitvaID IS NULL)
			AND (DaayitvaMaster.DaayitvaName LIKE CONCAT('%', @I_DaayitvaName ,'%') OR @I_DaayitvaName IS NULL)
            AND (DaayitvaMaster.DaayitvaForID = @I_DaayitvaForID OR @I_DaayitvaForID IS NULL)
			AND (DaayitvaMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (DaayitvaMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
	)
	,CTECount AS
	(
		SELECT COUNT(*) AS TotalRows FROM CTE
	)
	SELECT CTE.*
		,CTECount.TotalRows
	FROM CTE INNER JOIN CTECount ON 1=1
	ORDER BY DaayitvaName
	OFFSET (((@I_PageNo * @I_PageSize) - @I_PageSize)) ROWS
	FETCH NEXT @I_PageSize ROWS ONLY

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Daayitva Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetDaayitvaMasterDetails]
	@I_DaayitvaID INT=NULL,
	@I_IsActive BIT=NULL,
    @I_DaayitvaForID INT=NULL,
    @I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	SELECT 
		DaayitvaMaster.*
	FROM DaayitvaMaster  WITH(NOLOCK) 
		LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID = DaayitvaMaster.DaayitvaForID
		WHERE (DaayitvaMaster.DaayitvaID = @I_DaayitvaID OR @I_DaayitvaID IS NULL)
            AND (DaayitvaMaster.DaayitvaForID = @I_DaayitvaForID OR @I_DaayitvaForID IS NULL)
			AND (DaayitvaMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (DaayitvaMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL);

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Save Daayitva Master
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveDaayitvaMaster]
	@I_DaayitvaID INT=NULL
	,@I_DaayitvaName NVARCHAR(50)=NULL
    ,@I_DaayitvaForID INT=NULL
    ,@I_IsPravaasiDaayitva BIT=NULL
    ,@I_IsActive BIT=NULL
    ,@I_UserID INT=NULL
    ,@I_PraantID INT=NULL
    ,@I_NewDaayitvaID  INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		IF EXISTS(SELECT 1 FROM DaayitvaMaster WITH(NOLOCK) WHERE DaayitvaName = @I_DaayitvaName AND DaayitvaForID = @I_DaayitvaForID 
		AND DaayitvaID != @I_DaayitvaID
		AND PraantID = @I_PraantID AND IsActive = 1) 
		BEGIN
			Select 'Daayitva already exists' MSG
			RETURN
		END
	
		SET @I_NewDaayitvaID = @I_DaayitvaID;
    
		IF (@I_NewDaayitvaID = 0) 
		BEGIN
			INSERT INTO	
				DaayitvaMaster
				(
					DaayitvaName,
					DaayitvaForID,
					IsPravaasiDaayitva,
					PraantID,
					IsActive,
					ModifiedBy,
					ModifiedDate
				)
				VALUES
				(
					@I_DaayitvaName,
					@I_DaayitvaForID,
					@I_IsPravaasiDaayitva,
					@I_PraantID,
					@I_IsActive,
					@I_UserID,
					GETDATE()
				);
		  SET @I_NewDaayitvaID = SCOPE_IDENTITY()
		END
		ELSE
		BEGIN
			UPDATE DaayitvaMaster
			SET 
					DaayitvaName		=	@I_DaayitvaName,		
					DaayitvaForID		=	@I_DaayitvaForID,
					IsPravaasiDaayitva	=	@I_IsPravaasiDaayitva,
					IsActive			=	@I_IsActive,
					ModifiedBy			=	@I_UserID,
					ModifiedDate		=	GETDATE()
			WHERE 
				DaayitvaID			=	@I_DaayitvaID;
            
				SET @I_NewDaayitvaID = @I_DaayitvaID;
		END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Deactivating Daayitva Master
-- ======================================================
ALTER PROCEDURE [dbo].[spDeactivateDaayitvaMaster]
	@I_DaayitvaID INT=NULL
    ,@I_UserID INT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		UPDATE DaayitvaMaster
		Set 
			IsActive = 0 
			,ModifiedBy =	@I_UserID
			,ModifiedDate = GETDATE()
		WHERE DaayitvaID = @I_DaayitvaID AND PraantID = @I_PraantID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting GeoUnit GRID
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoUnitMasterForGrid]
	@I_AppUserID INT
	,@I_GeoUnitID INT=NULL
	,@I_GeoUnitName NVARCHAR(50)=NULL
	,@I_LevelID INT=NULL
	,@I_ParentBhaagID INT=NULL
	,@I_ParentNagarID INT=NULL
	,@I_ParentShaharID INT=NULL
	,@I_ParentMandalID INT=NULL
	,@I_ParentGraamID INT=NULL
	,@I_ParentVastiID INT=NULL
	,@I_IsActive BIT=NULL
	,@I_PageNo INT=1
	,@I_PageSize INT=10000
	,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @Marathi INT, @Hindi INT, @PrefLangID INT, @PraantID INT
	SELECT @PraantID=PraantID, @PrefLangID=PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) 
	WHERE SwayamsevakID=@I_AppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	;WITH CTE AS
	(
	SELECT 
		GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.PraantID
		,(CASE WHEN @PrefLangID=@Hindi THEN GeoUnitMaster.GeoUnitNameHindi
				WHEN @PrefLangID=@Marathi THEN GeoUnitMaster.GeoUnitNameMarathi
				ELSE GeoUnitMaster.GeoUnitName END) AS GeoUnitName
		,GeoUnitMaster.GeoUnitNameDevNaagari
		,GeoUnitMaster.LevelID
		,GeoUnitMaster.DisplaySequence
		,GeoUnitMaster.ParentKshetraID
		,GeoUnitMaster.ParentPraantID
		,GeoUnitMaster.ParentMahaanagarID
		,GeoUnitMaster.ParentVibhaagID
		,GeoUnitMaster.ParentBhaagID
		,GeoUnitMaster.ParentShaharID
		,GeoUnitMaster.ParentNagarID
		,GeoUnitMaster.ParentMandalID
		,GeoUnitMaster.ParentGraamID
		,GeoUnitMaster.ParentVastiID
		,GeoUnitMaster.HasGraaminKshetra
		,MahaNagar.GeoUnitName AS ParentMahaanagar
		,Vibhaag.GeoUnitName AS ParentVibhaag
		,Bhaag.GeoUnitName AS ParentBhaag
		,Nagar.GeoUnitName AS ParentNagar
		,Sahar.GeoUnitName AS ParentShahar
		,Mandal.GeoUnitName AS ParentMandal
		,Graam.GeoUnitName AS ParentGraam
		,Vasti.GeoUnitName AS ParentVasti
		,LevelMaster.LevelName
		,LevelMaster.Hierarchy
	FROM GeoUnitMaster  WITH(NOLOCK) 
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID = GeoUnitMaster.LevelID
	LEFT JOIN GeoUnitMaster AS MahaNagar WITH(NOLOCK) ON MahaNagar.GeoUnitID = GeoUnitMaster.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster AS Vibhaag WITH(NOLOCK) ON Vibhaag.GeoUnitID = GeoUnitMaster.ParentVibhaagID	
	LEFT JOIN GeoUnitMaster AS Bhaag WITH(NOLOCK) ON Bhaag.GeoUnitID = GeoUnitMaster.ParentBhaagID
	LEFT JOIN GeoUnitMaster AS Nagar WITH(NOLOCK) ON Nagar.GeoUnitID = GeoUnitMaster.ParentNagarID
	LEFT JOIN GeoUnitMaster AS Sahar WITH(NOLOCK) ON Sahar.GeoUnitID = GeoUnitMaster.ParentShaharID
	LEFT JOIN GeoUnitMaster AS Mandal WITH(NOLOCK) ON Mandal.GeoUnitID = GeoUnitMaster.ParentMandalID
	LEFT JOIN GeoUnitMaster AS Graam WITH(NOLOCK) ON Graam.GeoUnitID = GeoUnitMaster.ParentGraamID
	LEFT JOIN GeoUnitMaster AS Vasti WITH(NOLOCK) ON Vasti.GeoUnitID = GeoUnitMaster.ParentVastiID
	WHERE (GeoUnitMaster.GeoUnitID = @I_GeoUnitID OR @I_GeoUnitID IS NULL)
		AND (GeoUnitMaster.GeoUnitName LIKE CONCAT('%', @I_GeoUnitName ,'%') OR @I_GeoUnitName IS NULL)
		--AND (GeoUnitMaster.ParentMahaanagarID = @I_ParentMahaanagarID OR @I_ParentMahaanagarID IS NULL)
		--AND (GeoUnitMaster.ParentVibhaagID = @I_ParentVibhaagID OR @I_ParentVibhaagID IS NULL)
		AND (GeoUnitMaster.ParentBhaagID = @I_ParentBhaagID OR @I_ParentBhaagID IS NULL)
		AND (GeoUnitMaster.ParentNagarID = @I_ParentNagarID OR @I_ParentNagarID IS NULL)
		AND (GeoUnitMaster.ParentShaharID = @I_ParentShaharID OR @I_ParentShaharID IS NULL)
		AND (GeoUnitMaster.ParentMandalID = @I_ParentMandalID OR @I_ParentMandalID IS NULL)
		AND (GeoUnitMaster.ParentGraamID = @I_ParentGraamID OR @I_ParentGraamID IS NULL)
		AND (GeoUnitMaster.ParentVastiID = @I_ParentVastiID OR @I_ParentVastiID IS NULL)
		AND (GeoUnitMaster.LevelID = @I_LevelID OR @I_LevelID IS NULL)
		AND (GeoUnitMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
		AND (GeoUnitMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL)
	)
	,CTECount AS
	(
		SELECT COUNT(*) AS TotalRows FROM CTE
	)
	SELECT CTE.*
		,CTECount.TotalRows
	FROM CTE 
	INNER JOIN CTECount ON 1=1
	--ORDER BY  ParentMahaanagarID, ParentVibhaagID, ParentBhaagID, ParentNagarID, ParentShaharID , ParentMandalID,
	--	ParentGraamID ,ParentVastiID ,DisplaySequence
	ORDER BY  DisplaySequence
	OFFSET (((@I_PageNo * @I_PageSize) - @I_PageSize)) ROWS
	FETCH NEXT @I_PageSize ROWS ONLY
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting GeoUnit Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoUnitMasterDetails]
	@I_GeoUnitID INT=NULL
	,@I_GeoUnitName NVARCHAR(50)=NULL
    ,@I_LevelID INT=NULL
    ,@I_LevelName NVARCHAR(100)=NULL
    ,@I_ParentBhaagID INT=NULL
    ,@I_ParentNagarID INT=NULL
    ,@I_ParentShaharID INT=NULL
    ,@I_ParentMandalID INT=NULL
    ,@I_ParentGraamID INT=NULL
    ,@I_ParentVastiID INT=NULL
    ,@I_IsActive BIT=NULL
    ,@I_PraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	SELECT 
			GeoUnitMaster.*
            ,MahaNagar.GeoUnitName AS ParentMahaanagar
            ,Vibhaag.GeoUnitName AS ParentVibhaag
            ,Bhaag.GeoUnitName AS ParentBhaag
            ,Nagar.GeoUnitName AS ParentNagar
            ,Sahar.GeoUnitName AS ParentShahar
            ,Mandal.GeoUnitName AS ParentMandal
            ,Graam.GeoUnitName AS ParentGraam
            ,Vasti.GeoUnitName AS ParentVasti
            ,LevelMaster.LevelName
            ,LevelMaster.Hierarchy
            , Concat(LevelMaster.LevelID,'~',LevelMaster.Hierarchy) AS LevelIDAndHierarchy
		FROM GeoUnitMaster  WITH(NOLOCK) 
			LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID = GeoUnitMaster.LevelID
            LEFT JOIN GeoUnitMaster AS MahaNagar WITH(NOLOCK) ON MahaNagar.GeoUnitID = GeoUnitMaster.ParentMahaanagarID
            LEFT JOIN GeoUnitMaster AS Vibhaag WITH(NOLOCK) ON Vibhaag.GeoUnitID = GeoUnitMaster.ParentVibhaagID
            LEFT JOIN GeoUnitMaster AS Bhaag WITH(NOLOCK) ON Bhaag.GeoUnitID = GeoUnitMaster.ParentBhaagID
            LEFT JOIN GeoUnitMaster AS Nagar WITH(NOLOCK) ON Nagar.GeoUnitID = GeoUnitMaster.ParentNagarID
            LEFT JOIN GeoUnitMaster AS Sahar WITH(NOLOCK) ON Sahar.GeoUnitID = GeoUnitMaster.ParentShaharID
            LEFT JOIN GeoUnitMaster AS Mandal WITH(NOLOCK) ON Mandal.GeoUnitID = GeoUnitMaster.ParentMandalID
            LEFT JOIN GeoUnitMaster AS Graam WITH(NOLOCK) ON Graam.GeoUnitID = GeoUnitMaster.ParentGraamID
            LEFT JOIN GeoUnitMaster AS Vasti WITH(NOLOCK) ON Vasti.GeoUnitID = GeoUnitMaster.ParentVastiID
		WHERE (GeoUnitMaster.GeoUnitID = @I_GeoUnitID OR @I_GeoUnitID IS NULL)
			AND (GeoUnitMaster.GeoUnitName LIKE CONCAT('%', @I_GeoUnitName ,'%') OR @I_GeoUnitName IS NULL)
            --AND (GeoUnitMaster.ParentMahaanagarID = @I_ParentMahaanagarID OR @I_ParentMahaanagarID IS NULL)
            --AND (GeoUnitMaster.ParentVibhaagID = @I_ParentVibhaagID OR @I_ParentVibhaagID IS NULL)
            AND (GeoUnitMaster.ParentBhaagID = @I_ParentBhaagID OR @I_ParentBhaagID IS NULL)
            AND (GeoUnitMaster.ParentNagarID = @I_ParentNagarID OR @I_ParentNagarID IS NULL)
            AND (GeoUnitMaster.ParentShaharID = @I_ParentShaharID OR @I_ParentShaharID IS NULL)
            AND (GeoUnitMaster.ParentMandalID = @I_ParentMandalID OR @I_ParentMandalID IS NULL)
            AND (GeoUnitMaster.ParentGraamID = @I_ParentGraamID OR @I_ParentGraamID IS NULL)
            AND (GeoUnitMaster.ParentVastiID = @I_ParentVastiID OR @I_ParentVastiID IS NULL)
            AND (GeoUnitMaster.LevelID = @I_LevelID OR @I_LevelID IS NULL)
            AND (LevelMaster.LevelName = @I_LevelName OR @I_LevelName IS NULL)
			AND (GeoUnitMaster.IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (GeoUnitMaster.PraantID=@I_PraantID OR @I_PraantID IS NULL);
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Save Geo Unit
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveGeoUnitMaster]
	@I_GeoUnitID INT =NULL
	,@I_GeoUnitName NVARCHAR(50) =NULL
    ,@I_LevelID INT =NULL
    ,@I_DisplaySequence INT =NULL
    ,@I_ParentBhaagID INT =NULL
    ,@I_ParentNagarID INT =NULL
    ,@I_ParentShaharID INT =NULL
    ,@I_ParentMandalID INT =NULL
    ,@I_ParentGraamID INT =NULL
    ,@I_ParentVastiID INT =NULL
    ,@I_HasGraaminKshetra BIT =NULL
    ,@I_IsActive BIT =NULL
    ,@I_UserID INT =NULL
    ,@I_PraantID INT =NULL
    , @I_NewGeoUnitID  INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @vibhaagID INT, @mahaanagarID INT, @praantID INT, @kshetraID INT, @akhilBhaaratiyaID INT
	SELECT @vibhaagID=ParentVibhaagID, @mahaanagarID=ParentMahaanagarID, @praantID=ParentPraantID, @kshetraID=ParentKshetraID
		,@akhilBhaaratiyaID=ParentAkhilBhaaratiyaID FROM GeoUnitMaster WITH(NOLOCK)
	WHERE GeoUnitID=@I_ParentBhaagID;
	BEGIN TRY	
		SET @I_NewGeoUnitID = @I_GeoUnitID;
    
		IF EXISTS(SELECT 1 FROM GeoUnitMaster WITH(NOLOCK) WHERE GeoUnitName=@I_GeoUnitName AND LevelID = @I_LevelID 
			AND ISNULL(ParentMahaanagarID,0) = ISNULL(@mahaanagarID,0) AND ISNULL(ParentVibhaagID,0) = ISNULL(@vibhaagID,0) 
			AND ISNULL(ParentBhaagID,0) = ISNULL(@I_ParentBhaagID,0) AND ISNULL(ParentNagarID,0) = ISNULL(@I_ParentNagarID,0)
			AND ISNULL(ParentShaharID,0) = ISNULL(@I_ParentShaharID,0) AND ISNULL(ParentMandalID,0) = ISNULL(@I_ParentMandalID,0)
			AND ISNULL(ParentGraamID,0) = ISNULL(@I_ParentGraamID,0) AND ISNULL(ParentVastiID,0) = ISNULL(@I_ParentVastiID,0) 
			AND GeoUnitID != @I_GeoUnitID AND PraantID = @I_PraantID AND IsActive = 1) 
		BEGIN
			 SELECT 'Unit Already Exists in given Parent' MSG
			 RETURN
		END
    
		IF (@I_NewGeoUnitID = 0) 
		BEGIN
			INSERT INTO GeoUnitMaster
			(
				PraantID,
				GeoUnitName,
				GeoUnitNameDevNaagari,
				GeoUnitNameHindi,
				GeoUnitNameMarathi,
				LevelID,
				DisplaySequence,
				ParentAkhilBhaaratiyaID,
				ParentKshetraID,
				ParentPraantID,
				ParentMahaanagarID,
				ParentVibhaagID,
				ParentBhaagID,
				ParentNagarID,
				ParentShaharID,
				ParentMandalID,
				ParentGraamID,
				ParentVastiID,
				HasGraaminKshetra,
				IsActive,
				ModifiedBy,
				ModifiedDate
			)
			VALUES
			(
				@I_PraantID
				,@I_GeoUnitName 
				,@I_GeoUnitName 
				,@I_GeoUnitName 
				,@I_GeoUnitName 
				,@I_LevelID 
				,@I_DisplaySequence 
				,@akhilBhaaratiyaID
				,@kshetraID
				,@praantID
				,@mahaanagarID 
				,@vibhaagID 
				,@I_ParentBhaagID 
				,@I_ParentNagarID 
				,@I_ParentShaharID 
				,@I_ParentMandalID 
				,@I_ParentGraamID 
				,@I_ParentVastiID 
				,@I_HasGraaminKshetra 
				,@I_IsActive 
				,@I_UserID 
				,GETDATE()
			);
		  SET @I_NewGeoUnitID = SCOPE_IDENTITY()
		END
		ELSE
		BEGIN
			UPDATE GeoUnitMaster
			SET 
					GeoUnitName=@I_GeoUnitName, 
					GeoUnitNameDevNaagari=@I_GeoUnitName, 
					GeoUnitNameHindi=@I_GeoUnitName, 
					GeoUnitNameMarathi=@I_GeoUnitName, 
					LevelID=@I_LevelID,
					DisplaySequence=@I_DisplaySequence ,
					ParentMahaanagarID=@mahaanagarID,
					ParentVibhaagID=@vibhaagID ,
					ParentBhaagID=@I_ParentBhaagID ,
					ParentNagarID=@I_ParentNagarID ,
					ParentShaharID=@I_ParentShaharID ,
					ParentMandalID=@I_ParentMandalID ,
					ParentGraamID=@I_ParentGraamID ,
					ParentVastiID=@I_ParentVastiID,
					HasGraaminKshetra=@I_HasGraaminKshetra,
					IsActive=@I_IsActive ,
					ModifiedBy=@I_UserID ,
					ModifiedDate=GETDATE()
			WHERE 
				GeoUnitID			=	@I_GeoUnitID;
            
				SET @I_NewGeoUnitID = @I_GeoUnitID;
		END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Deactivating Geo Unit
-- ======================================================
ALTER PROCEDURE [dbo].[spDeactivateGeoUnitMaster]
	@I_GeoUnitID INT =NULL
    ,@I_UserID INT =NULL
    ,@I_PraantID INT =NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		IF EXISTS(SELECT 1 FROM GeoUnitMaster WITH(NOLOCK) WHERE 
							(ParentMahaanagarID = @I_GeoUnitID OR ParentVibhaagID = @I_GeoUnitID 
                            OR ParentBhaagID = @I_GeoUnitID OR ParentNagarID = @I_GeoUnitID
                            OR ParentShaharID = @I_GeoUnitID OR ParentMandalID = @I_GeoUnitID
                            OR ParentGraamID = @I_GeoUnitID OR ParentVastiID = @I_GeoUnitID)
                            AND PraantID = @I_PraantID) 
		BEGIN
			SELECT 'Cannot Delete Unit Is Already assigned as Parent.' MSG
			RETURN
		END
        
		UPDATE GeoUnitMaster
		Set 
			IsActive = 0 
			,ModifiedBy =	@I_UserID
			,ModifiedDate = GETDATE()
		WHERE GeoUnitID	= @I_GeoUnitID AND PraantID = @I_PraantID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting ValidateUser for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spValidateAppUser]
	@iMobileNumber NVARCHAR(50)=NULL
	,@iPassword NVARCHAR(50)=NULL
	,@iLastSyncTimeStamp NVARCHAR(16)=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @PraantID INT, @AppUserID INT, @Marathi INT, @Hindi INT, @English INT, @PrefLangID INT;
	DECLARE @LastSyncTime datetime;

	DECLARE @DaayitvaForIDAbhiyaan INT, @DaayitvaForIDSangha INT, @My_DaayitvaGeoUnitID INT, @VastiLevelID INT;
	DECLARE @BhaagLevelID INT, @NagarLevelID INT, @ShaharLevelID INT, @MandalLevelID INT, @GraamLevelID INT;
	DECLARE @GenderIDWomen INT, @GenderIDMen INT, @GenderIDOther INT;
	DECLARE @My_DaayitvaLevelName NVARCHAR(20);

	BEGIN TRY	
	IF NOT EXISTS(SELECT 1 FROM SwayamsevakMaster WHERE MobileNumber=@iMobileNumber 
		AND AppPassword=@iPassword AND IsActive=1) 
	BEGIN
		SELECT 'Incorrect Credentials, Please Try Again' MSG
		RETURN
	END
	IF (@iLastSyncTimeStamp IS NULL OR @iLastSyncTimeStamp= '') 
	BEGIN
		SET @LastSyncTime = NULL;
	END
		ELSE 
	BEGIN
		SET @LastSyncTime=FORMAT((CONVERT(datetime,@iLastSyncTimeStamp)),'yyyy/MM/dd hh:mm:ss');
	END

	SET @AppUserID = (SELECT SwayamsevakID FROM SwayamsevakMaster 
		WHERE MobileNumber=@iMobileNumber AND AppPassword=@iPassword 
		AND IsActive=1);
	SET @PraantID = (SELECT PraantID FROM SwayamsevakMaster 
		WHERE SwayamsevakID=@AppUserID);

	IF NOT EXISTS(SELECT 1 FROM SwayamsevakDaayitva WITH(NOLOCK) WHERE SwayamsevakID=@AppUserID	AND IsCurrent=1 AND IsActive=1) OR
	NOT EXISTS(SELECT 1 FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@AppUserID AND CanUseApp=1 AND IsActive=1)
	BEGIN
		SELECT 'You Are NOT Authorized To Use This Service!' MSG
		RETURN
	END 
	
	IF ISNULL(@PraantID,0)=0
	BEGIN
		SELECT 'Praant Data Is Not Available' MSG
		RETURN
	END

	IF EXISTS(SELECT 1 FROM LogInHistory WHERE LogInHistory.SwayamsevakID=@AppUserID) 
	BEGIN
		UPDATE LogInHistory SET 
			LogInTimeStamp=GETDATE()
		WHERE LogInHistory.SwayamsevakID=@AppUserID
	END
	ELSE
	BEGIN
		INSERT INTO LogInHistory(PraantID,SwayamsevakID,LogInTimeStamp) 
		VALUES (@PraantID,@AppUserID,GETDATE())
	END 

	SET @BhaagLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND LevelName='Bhaag');
	SET @NagarLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND LevelName='Nagar');
	SET @ShaharLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND LevelName='Shahar');
	SET @MandalLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND LevelName='Mandal');
	SET @GraamLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND LevelName='Graam');
	SET @VastiLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND LevelName='Vasti');
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='PreferredLanguage'
		AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='PreferredLanguage'
		AND Code='Hindi');
	SET @English=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='PreferredLanguage'
		AND Code='English');
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@AppUserID);

	SELECT PraantID
		,PraantCode
		,PraantName
		,PasswordExpiryDayCount
	FROM PraantMaster WITH(NOLOCK) WHERE PraantID=@PraantID;

	SELECT StaticID
		,PraantID
		,EntityType
		,Code
		,(CASE WHEN @PrefLangID=@Hindi THEN CodeForDisplayHindi
			WHEN @PrefLangID=@Marathi THEN CodeForDisplayMarathi
			ELSE CodeForDisplay END) AS CodeForDisplay
		,DisplaySequence
	FROM StaticMaster WITH(NOLOCK) 
	WHERE PraantID=@PraantID
		--AND (ModifiedDate>@LastSyncTime OR @LastSyncTime IS NULL)
		AND IsActive=1;

	SELECT StateID
		,GSTStateCode
		,Code
		--,StateName
		,(CASE WHEN @PrefLangID=@Hindi THEN StateNameHindi
			WHEN @PrefLangID=@Marathi THEN StateNameMarathi
			ELSE StateName END) AS StateName
	FROM StateMaster WITH(NOLOCK) 
	WHERE IsActive=1
		--AND (ModifiedDate>@LastSyncTime OR @LastSyncTime IS NULL)
	ORDER BY StateName;

	SELECT LevelID
		,PraantID
		,(CASE WHEN @PrefLangID=@Hindi THEN LevelHindi
			WHEN @PrefLangID=@Marathi THEN LevelMarathi
			ELSE LevelEnglish END) AS NameForDisplay
		,LevelName
		,Hierarchy
	FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		--AND (ModifiedDate>@LastSyncTime  OR @LastSyncTime IS NULL)
		AND IsActive=1
	ORDER BY Hierarchy, LevelName;

	SELECT GatividhiID
		,PraantID
		--,GatividhiName
		,(CASE WHEN @PrefLangID=@Hindi THEN GatividhiNameHindi
			WHEN @PrefLangID=@Marathi THEN GatividhiNameMarathi
			ELSE GatividhiName END) AS GatividhiName
	FROM GatividhiMaster WITH(NOLOCK) WHERE PraantID=@PraantID
		--AND (ModifiedDate>@LastSyncTime  OR @LastSyncTime IS NULL)
		AND IsActive=1
	ORDER BY GatividhiName;

	SELECT AayaamID
		,PraantID
		--,AayaamName
		,(CASE WHEN @PrefLangID=@Hindi THEN AayaamNameHindi
			WHEN @PrefLangID=@Marathi THEN AayaamNameMarathi
			ELSE AayaamName END) AS AayaamName
	FROM AayaamMaster WITH(NOLOCK) WHERE PraantID=@PraantID
		--AND (ModifiedDate>@LastSyncTime  OR @LastSyncTime IS NULL)
		AND IsActive=1
	ORDER BY AayaamName;

	SELECT DaayitvaID
		,DaayitvaMaster.PraantID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaNameHindi
			WHEN @PrefLangID=@Marathi THEN DaayitvaNameMarathi
			ELSE DaayitvaNameEnglish END) AS DaayitvaName
		,DaayitvaForID
		,StaticMaster.Code AS DaayitvaForCode
	FROM DaayitvaMaster WITH(NOLOCK) 
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=DaayitvaForID 
		AND StaticMaster.EntityType='DaayitvaFor'
		AND StaticMaster.PraantID=DaayitvaMaster.PraantID
		AND StaticMaster.IsActive=1
	WHERE DaayitvaMaster.PraantID=@PraantID AND DaayitvaMaster.IsActive=1;
		--AND (DaayitvaMaster.ModifiedDate>@LastSyncTime  OR @LastSyncTime IS NULL);

	SELECT GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.PraantID
		,(CASE WHEN @PrefLangID=@Marathi THEN GeoUnitMaster.GeoUnitNameMarathi	
		WHEN @PrefLangID=@Hindi THEN GeoUnitMaster.GeoUnitNameHindi
		ELSE GeoUnitMaster.GeoUnitName END) AS GeoUnitName 
		,GeoUnitMaster.LevelID
		,GeoUnitMaster.DisplaySequence
		,GeoUnitMaster.HasGraaminKshetra
		,GeoUnitMaster.ParentKshetraID
		,GeoUnitMaster.ParentPraantID
		,GeoUnitMaster.ParentMahaanagarID
		,GeoUnitMaster.ParentVibhaagID
		,GeoUnitMaster.ParentBhaagID
		,GeoUnitMaster.ParentNagarID
		,GeoUnitMaster.ParentShaharID
		,GeoUnitMaster.ParentMandalID
		,GeoUnitMaster.ParentGraamID
		,GeoUnitMaster.ParentVastiID

		,GeoUnitMaster.ParentAkhilBhaaratiyaID
		,GeoUnitMaster.ParentUpaNagarID
	FROM GeoUnitMaster WITH(NOLOCK) 
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=@AppUserID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN GeoUnitMaster MyDaayitvaGeoUnit WITH(NOLOCK) ON MyDaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	WHERE GeoUnitMaster.PraantID=@PraantID AND GeoUnitMaster.IsActive=1
		AND ((LevelMaster.LevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Praant' AND GeoUnitMaster.ParentPraantID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Graam' AND GeoUnitMaster.ParentGraamID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Vasti' AND GeoUnitMaster.ParentVastiID=SwayamsevakDaayitva.DaayitvaGeoUnitID)

			OR (LevelMaster.LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=SwayamsevakDaayitva.DaayitvaGeoUnitID)

			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentKshetraID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentPraantID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentMahaanagarID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentVibhaagID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentBhaagID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentNagarID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentShaharID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentMandalID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentGraamID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentVastiID

			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentAkhilBhaaratiyaID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentUpaNagarID

			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.GeoUnitID);
		--AND (GeoUnitMaster.ModifiedDate>@LastSyncTime  OR @LastSyncTime IS NULL);

	/* Details of the logged-in user */
	SELECT SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakOtherInfo.BirthDate
		,SwayamsevakMaster.PreferredLanguageID
		,PrefLanguage.Code AS PreferredLanguageCode
		,LinkedVasti.GeoUnitID AS LinkedVastiID
		,(CASE WHEN @PrefLangID=@Marathi THEN LinkedVasti.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN LinkedVasti.GeoUnitNameHindi
			ELSE LinkedVasti.GeoUnitName END) AS LinkedVastiName
		,LinkedGraam.GeoUnitID AS LinkedGraamID
		,(CASE WHEN @PrefLangID=@Marathi THEN LinkedGraam.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN LinkedGraam.GeoUnitNameHindi
			ELSE LinkedGraam.GeoUnitName END) AS LinkedGraamName
		,SwayamsevakMaster.LinkedShaakhaaID
		,(CASE WHEN @PrefLangID=@Marathi THEN LinkedShaakhaa.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN LinkedShaakhaa.GeoUnitNameHindi
			ELSE LinkedShaakhaa.GeoUnitName END) AS LinkedShaakhaaName
		,SwayamsevakDaayitva.DaayitvaID
		--,(CASE WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
		--	WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
		--	ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,DaayitvaMaster.DaayitvaName 
		,SwayamsevakDaayitva.LevelID
		--,(CASE WHEN @PrefLangID=@Marathi THEN LevelMaster.LevelMarathi
		--	WHEN @PrefLangID=@Hindi THEN LevelMaster.LevelHindi
		--	ELSE LevelMaster.LevelEnglish END) AS LevelName
		,LevelMaster.LevelName
		,SwayamsevakDaayitva.SwayamsevakDaayitvaID
		,DaayitvaGeoUnit.GeoUnitID AS DaayitvaGeoUnitID
		,(CASE WHEN @PrefLangID=@Marathi THEN DaayitvaGeoUnit.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN DaayitvaGeoUnit.GeoUnitNameHindi
			ELSE DaayitvaGeoUnit.GeoUnitName END) AS DaayitvaGeoUnitName
		,SwayamsevakDaayitva.StartYear AS DaayitvaStartYear
		,(SELECT CONCAT(
			(CASE WHEN @PrefLangID=@Marathi THEN MyGeoUnit.GeoUnitNameMarathi
				WHEN @PrefLangID=@Hindi THEN MyGeoUnit.GeoUnitNameHindi
				ELSE MyGeoUnit.GeoUnitName END)
			,(CASE WHEN ParentMandal.GeoUnitName IS NULL THEN '' ELSE 
				CONCAT('->',
				(CASE WHEN @PrefLangID=@Marathi THEN ParentMandal.GeoUnitNameMarathi
					WHEN @PrefLangID=@Hindi THEN ParentMandal.GeoUnitNameHindi
					ELSE ParentMandal.GeoUnitName END)
				) 
			END)
			,(CASE WHEN ParentUpaNagar.GeoUnitName IS NULL THEN '' ELSE 
				CONCAT('->',
				(CASE WHEN @PrefLangID=@Marathi THEN ParentUpaNagar.GeoUnitNameMarathi
					WHEN @PrefLangID=@Hindi THEN ParentUpaNagar.GeoUnitNameHindi
					ELSE ParentUpaNagar.GeoUnitName END)
				) 
			END)
			,'->',ParentNagar.GeoUnitName
			,(CASE WHEN ParentShahar.GeoUnitName IS NULL THEN '' ELSE 
				CONCAT('->',
				(CASE WHEN @PrefLangID=@Marathi THEN ParentShahar.GeoUnitNameMarathi
					WHEN @PrefLangID=@Hindi THEN ParentShahar.GeoUnitNameHindi
					ELSE ParentShahar.GeoUnitName END)
				) 
			END)
			,'->',(CASE WHEN @PrefLangID=@Marathi THEN ParentBhaag.GeoUnitNameMarathi
				WHEN @PrefLangID=@Hindi THEN ParentBhaag.GeoUnitNameHindi
				ELSE ParentBhaag.GeoUnitName END)
			) AS LinkedHierarchy
			FROM GeoUnitMaster MyGeoUnit WITH(NOLOCK) 
			LEFT JOIN GeoUnitMaster ParentMandal WITH(NOLOCK) ON ParentMandal.GeoUnitID=MyGeoUnit.ParentMandalID
			INNER JOIN GeoUnitMaster ParentNagar WITH(NOLOCK) ON ParentNagar.GeoUnitID=MyGeoUnit.ParentNagarID
			LEFT JOIN GeoUnitMaster ParentUpaNagar WITH(NOLOCK) ON ParentUpaNagar.GeoUnitID=MyGeoUnit.ParentUpaNagarID
			LEFT JOIN GeoUnitMaster ParentShahar WITH(NOLOCK) ON ParentShahar.GeoUnitID=MyGeoUnit.ParentShaharID
			INNER JOIN GeoUnitMaster ParentBhaag WITH(NOLOCK) ON ParentBhaag.GeoUnitID=MyGeoUnit.ParentBhaagID
			WHERE MyGeoUnit.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
		) AS LinkedGeoUnitHierarchy
		,SwayamsevakMaster.IsFirstLogin
		,LogInHistory.LogInTimeStamp AS LastLoginTimeStamp
		,PraantMaster.DataUpdatedTimeStamp
		,DaayitvaMaster.IsPravaasiDaayitva
	FROM SwayamsevakMaster WITH(NOLOCK) 
	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.EntityType='PreferredLanguage'
		AND PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
		AND PrefLanguage.IsActive=1
	LEFT JOIN GeoUnitMaster LinkedVasti WITH(NOLOCK) ON LinkedVasti.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID AND LinkedVasti.LevelID=2
		AND LinkedVasti.IsActive=1
	LEFT JOIN GeoUnitMaster LinkedGraam WITH(NOLOCK) ON LinkedGraam.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID AND LinkedVasti.LevelID=3
		AND LinkedGraam.IsActive=1
	LEFT JOIN GeoUnitMaster LinkedShaakhaa WITH(NOLOCK) ON LinkedShaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
		AND LinkedShaakhaa.IsActive=1
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakDaayitva.IsCurrent=1
		AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.PraantID=SwayamsevakMaster.PraantID
		AND DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.PraantID=SwayamsevakMaster.PraantID
		AND LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN GeoUnitMaster DaayitvaGeoUnit WITH(NOLOCK) ON DaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
		AND DaayitvaGeoUnit.IsActive=1
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID
		AND GatividhiMaster.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID
		AND AayaamMaster.IsActive=1
	LEFT JOIN LogInHistory WITH(NOLOCK) ON LogInHistory.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
	LEFT JOIN PraantMaster WITH(NOLOCK) ON PraantMaster.PraantID=SwayamsevakMaster.PraantID
	WHERE SwayamsevakMaster.SwayamsevakID=@AppUserID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 12-05-2021
-- Description:	Getting Swayamsevak for APP grid
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevaksForAppGrid]
	@iAppUserID INT
	,@iSearchCriteria NVARCHAR(50)=NULL
	,@iBloodGroupID INT=NULL
	,@iMotherTongueID INT=NULL
	,@iShaakhaaExperienceYearID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iIsPratidnyit BIT=NULL
	,@iPratidnyaYear INT=NULL
	,@iIsGanaveshComplete BIT=NULL
	,@iNoCap BIT=NULL
	,@iNoShirt BIT=NULL
	,@iNoPant BIT=NULL
	,@iNoBelt BIT=NULL
	,@iNoShoes BIT=NULL
	,@iNoSocks BIT=NULL
	,@iNoDanda BIT=NULL
	,@iVehicleType NVARCHAR(10)=NULL
	,@iHasDriver BIT=NULL
	,@iSanghaShikshanCode NVARCHAR(15)=NULL
	,@iSanghaShikshanYearFrom INT=NULL
	,@iSanghaShikshanYearTo INT=NULL
	,@iHasBeenOTCShikshak BIT=NULL
	,@iMukhyaShaaririkVishayCodes NVARCHAR(70)=NULL
	,@iAnyaShaaririkVishayCodes NVARCHAR(70)=NULL

	,@iPrathamVaadyaCodes NVARCHAR(70)=NULL
	,@iDwitiyaVaadyaCodes NVARCHAR(70)=NULL
	,@iTrutiyaVaadyaCodes NVARCHAR(70)=NULL
	,@iAnyaVaadyaCodes NVARCHAR(70)=NULL
	
	,@iIsUnderstandLipiPrathamVaadya BIT=NULL
	,@iIsUnderstandLipiDwitiyaVaadya BIT=NULL
	,@iIsUnderstandLipiTrutiyaVaadya BIT=NULL
	,@iIsUnderstandLipiAnyaVaadya BIT=NULL
	,@iRachanaaCountPrathamVaadya INT=NULL
	,@iRachanaaCountDwitiyaVaadya INT=NULL
	,@iRachanaaCountTrutiyaVaadya INT=NULL
	,@iRachanaaCountAnyaVaadya INT=NULL

	,@iOccupationCategoryID INT=NULL
	,@iEducationUniversityID INT=NULL
	,@iEducationUniversityName NVARCHAR(50)=NULL
	,@iEducationInstitutionID INT=NULL
	,@iEducationInstitutionName NVARCHAR(50)=NULL
	,@iEducationProgramID INT=NULL
	,@iEducationProgramName NVARCHAR(50)=NULL
	,@iEducationCourseID INT=NULL
	,@iEducationCourseName NVARCHAR(50)=NULL
	,@iEducationStandardID INT=NULL
	,@iEducationStandardName NVARCHAR(50)=NULL

	,@iGovernmentDepartment NVARCHAR(50)=NULL
	,@iDesignation NVARCHAR(50)=NULL
	,@iOfficeLocation NVARCHAR(50)=NULL
	,@iWeeklyOffDayIDs NVARCHAR(50)=NULL
	,@iOrganizationName NVARCHAR(50)=NULL
	,@iIndustryVertical NVARCHAR(50)=NULL
	,@iOrganizationAtRetirement NVARCHAR(50)=NULL
	,@iDesignationAtRetirement NVARCHAR(50)=NULL
	,@iDepartmentAtRetirement NVARCHAR(50)=NULL
	,@iDaayitvaForID INT=NULL
	,@iDaayitvaID INT=NULL
	,@iDaayitvaLevelID INT=NULL
	,@iDaayitvaGeoUnitID INT=NULL
	,@iIsNoDaayitva BIT=NULL
	,@iIsPravaasi BIT=NULL
	,@iSanghaPreritSansthaaID INT=NULL
	,@iSocialOrganizationName NVARCHAR(100)=NULL
	,@iSortOrder NVARCHAR(50)=NULL
AS
BEGIN
	DECLARE @I_PraantID INT, @My_DaayitvaGeoUnitID INT, @I_DaayitvaForIDSanghaPrerit INT, @I_DaayitvaForIDSocialOrg INT;
	DECLARE @I_DaayitvaForIDSangha INT, @I_DaayitvaForIDGatividhi INT, @I_DaayitvaForIDAayaam INT;
	DECLARE @My_DaayitvaLevelName NVARCHAR(20), @PrefLangID INT, @Marathi INT, @Hindi INT;
    
	SET @I_PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @I_DaayitvaForIDSanghaPrerit=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='SanghaPreritSansthaa');
	SET @I_DaayitvaForIDSocialOrg=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='OtherSocialOrganization');
	SET @I_DaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Sangha');
	SET @I_DaayitvaForIDGatividhi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Gatividhi');
	SET @I_DaayitvaForIDAayaam=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Aayaam');

	SET @iSanghaShikshanYearFrom=ISNULL(@iSanghaShikshanYearFrom,1950);
	SET @iSanghaShikshanYearTo=ISNULL(@iSanghaShikshanYearTo,YEAR(GETDATE()));

	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);

	SELECT @My_DaayitvaLevelName=LevelName, @My_DaayitvaGeoUnitID=DaayitvaGeoUnitID FROM SwayamsevakDaayitva WITH(NOLOCK) 
		INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1;
	--SET @My_DaayitvaGeoUnitID=(SELECT DaayitvaGeoUnitID FROM SwayamsevakDaayitva WITH(NOLOCK) WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
	--	AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1);

	IF ISNULL(@iSortOrder,'')=''
		SET @iSortOrder='FullName';

	SELECT DISTINCT GUM.GeoUnitID 
		,GUM.GeoUnitName
		,SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakMaster.CanUseApp
		,SwayamsevakDaayitva.DaayitvaID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
			WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,SwayamsevakDaayitva.LevelID
		,(CASE WHEN @PrefLangID=@Hindi THEN LevelMaster.LevelHindi
			WHEN @PrefLangID=@Marathi THEN LevelMaster.LevelMarathi
			ELSE LevelMaster.LevelEnglish END) AS LevelName
		,SwayamsevakDaayitva.SwayamsevakDaayitvaID
		,DaayitvaGeoUnit.GeoUnitID AS DaayitvaGeoUnitID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaGeoUnit.GeoUnitNameHindi 
			WHEN @PrefLangID=@Marathi THEN DaayitvaGeoUnit.GeoUnitNameMarathi
			ELSe DaayitvaGeoUnit.GeoUnitName END) AS DaayitvaGeoUnitName
		,SwayamsevakDaayitva.StartYear AS DaayitvaStartYear
		--,GatividhiMaster.GatividhiName
		,(CASE WHEN @PrefLangID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
				WHEN @PrefLangID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
				ELSE GatividhiMaster.GatividhiName END) AS GatividhiName

		--,AayaamMaster.AayaamName
		,(CASE WHEN @PrefLangID=@Hindi THEN AayaamMaster.AayaamNameHindi
				WHEN @PrefLangID=@Marathi THEN AayaamMaster.AayaamNameMarathi
				ELSE AayaamMaster.AayaamName END) AS AayaamName

		--,SanghaPreritSansthaa.SansthaaName
		,(CASE WHEN @PrefLangID=@Hindi THEN SanghaPreritSansthaa.SansthaaNameHindi
				WHEN @PrefLangID=@Marathi THEN SanghaPreritSansthaa.SansthaaNameMarathi
				ELSE SanghaPreritSansthaa.SansthaaName END) AS SansthaaName
		,SwayamsevakOtherDaayitva.SocialOrganizationName

		,(CASE WHEN @iSortOrder='FullName' THEN SwayamsevakMaster.FullName 
		WHEN @iSortOrder='SwayamsevakID' THEN RIGHT('000000' + CONVERT(NVARCHAR,SwayamsevakMaster.SwayamsevakID), 6) END) AS SortField
	FROM GeoUnitMaster GUM WITH(NOLOCK)
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.LinkedGeoUnitID=GUM.GeoUnitID OR SwayamsevakMaster.LinkedShaakhaaID=GUM.GeoUnitID
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster DaayitvaGeoUnit WITH(NOLOCK) ON DaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
		AND DaayitvaGeoUnit.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID AND DaayitvaMaster.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID AND LevelMaster.IsActive=1
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID
		AND GatividhiMaster.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID
		AND AayaamMaster.IsActive=1

	LEFT JOIN SwayamsevakOtherDaayitva WITH(NOLOCK) ON SwayamsevakOtherDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakOtherDaayitva.IsCurrent=1 AND SwayamsevakOtherDaayitva.IsActive=1
	LEFT JOIN SanghaPreritSansthaa WITH(NOLOCK) ON SanghaPreritSansthaa.SanghaPreritSansthaaID=SwayamsevakOtherDaayitva.SanghaPreritSansthaaID

	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		 AND SwayamsevakOtherInfo.IsActive=1
	LEFT JOIN SwayamsevakSanghaShikshan WITH(NOLOCK) ON SwayamsevakSanghaShikshan.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakSanghaShikshan.IsActive=1
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakOccupation.IsActive=1

	LEFT JOIN GeoUnitMaster ParentKshetra WITH(NOLOCK) ON ParentKshetra.GeoUnitID=GUM.ParentKshetraID
	LEFT JOIN GeoUnitMaster ParentPraant WITH(NOLOCK) ON ParentPraant.GeoUnitID=GUM.ParentPraantID
	LEFT JOIN GeoUnitMaster ParentMahaanagar WITH(NOLOCK) ON ParentMahaanagar.GeoUnitID=GUM.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster ParentVibhaag WITH(NOLOCK) ON ParentVibhaag.GeoUnitID=GUM.ParentVibhaagID
	LEFT JOIN GeoUnitMaster ParentBhaag WITH(NOLOCK) ON ParentBhaag.GeoUnitID=GUM.ParentBhaagID
	LEFT JOIN GeoUnitMaster ParentNagar WITH(NOLOCK) ON ParentNagar.GeoUnitID=GUM.ParentNagarID
	LEFT JOIN GeoUnitMaster ParentShahar WITH(NOLOCK) ON ParentShahar.GeoUnitID=GUM.ParentShaharID
	LEFT JOIN GeoUnitMaster ParentMandal WITH(NOLOCK) ON ParentMandal.GeoUnitID=GUM.ParentMandalID
	LEFT JOIN GeoUnitMaster ParentGraam WITH(NOLOCK) ON ParentGraam.GeoUnitID=GUM.ParentGraamID
	LEFT JOIN GeoUnitMaster ParentVasti WITH(NOLOCK) ON ParentVasti.GeoUnitID=GUM.ParentVastiID

	LEFT JOIN GeoUnitMaster ParentAkhilBhaaratiya WITH(NOLOCK) ON ParentAkhilBhaaratiya.GeoUnitID=GUM.ParentAkhilBhaaratiyaID
	LEFT JOIN GeoUnitMaster ParentUpaNagar WITH(NOLOCK) ON ParentUpaNagar.GeoUnitID=GUM.ParentUpaNagarID
    
	WHERE GUM.PraantID=@I_PraantID
		AND GUM.IsActive=1 
		AND ((@My_DaayitvaLevelName='Kshetra' AND GUM.ParentKshetraID=@My_DaayitvaGeoUnitID)	
			OR (@My_DaayitvaLevelName='Praant' AND GUM.ParentPraantID=@My_DaayitvaGeoUnitID)	
			OR (@My_DaayitvaLevelName='Mahaanagar' AND GUM.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Vibhaag' AND GUM.ParentVibhaagID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Bhaag' AND GUM.ParentBhaagID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Shahar' AND GUM.ParentShaharID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Nagar' AND GUM.ParentNagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Mandal' AND GUM.ParentMandalID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Graam' AND GUM.ParentGraamID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Vasti' AND GUM.ParentVastiID=@My_DaayitvaGeoUnitID)

			OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND GUM.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='UpaNagar' AND GUM.ParentUpaNagarID=@My_DaayitvaGeoUnitID)

			OR GUM.GeoUnitID=@My_DaayitvaGeoUnitID
		)
		AND SwayamsevakMaster.IsActive=1 
		AND (SwayamsevakOtherInfo.BloodGroupID=@iBloodGroupID OR @iBloodGroupID IS NULL)
		AND (SwayamsevakOtherInfo.MotherTongueID=@iMotherTongueID OR @iMotherTongueID IS NULL)
		AND (SwayamsevakOtherInfo.ShaakhaaExperienceYearID=@iShaakhaaExperienceYearID OR ISNULL(@iShaakhaaExperienceYearID,0)=0)
		AND (GUM.GeoUnitID=@iGeoUnitID OR GUM.ParentMandalID=@iGeoUnitID OR GUM.ParentNagarID=@iGeoUnitID OR GUM.ParentShaharID=@iGeoUnitID 
			OR GUM.ParentBhaagID=@iGeoUnitID OR GUM.ParentGraamID=@iGeoUnitID OR GUM.ParentVastiID=@iGeoUnitID OR GUM.ParentUpaNagarID=@iGeoUnitID
			OR @iGeoUnitID IS NULL)
		AND ((SwayamsevakOtherInfo.IsPratidnyit=1 AND @iIsPratidnyit=1) OR ISNULL(@iIsPratidnyit,0)=0)
		AND (SwayamsevakOtherInfo.PratidnyaYear=@iPratidnyaYear OR @iPratidnyaYear IS NULL)

		AND ((SwayamsevakOtherInfo.IsGanaveshComplete=@iIsGanaveshComplete AND @iIsGanaveshComplete=1) OR ISNULL(@iIsGanaveshComplete,0)=0)
		AND ((ISNULL(SwayamsevakOtherInfo.HasCap,0)=0 AND @iNoCap=1) OR (ISNULL(SwayamsevakOtherInfo.HasShirt,0)=0 AND @iNoShirt=1) OR 
			(ISNULL(SwayamsevakOtherInfo.HasPant,0)=0 AND @iNoPant=1) OR (ISNULL(SwayamsevakOtherInfo.HasBelt,0)=0 AND @iNoBelt=1) OR 
			(ISNULL(SwayamsevakOtherInfo.HasShoes,0)=0 AND @iNoShoes=1) OR (ISNULL(SwayamsevakOtherInfo.HasSocks,0)=0 AND @iNoSocks=1) OR 
			(ISNULL(SwayamsevakOtherInfo.HasDanda,0)=0 AND @iNoDanda=1) OR 
			(ISNULL(@iNoCap,0)=0 AND ISNULL(@iNoShirt,0)=0  AND ISNULL(@iNoPant,0)=0 AND ISNULL(@iNoBelt,0)=0 AND ISNULL(@iNoShoes,0)=0
				AND ISNULL(@iNoSocks,0)=0 AND ISNULL(@iNoDanda,0)=0))
		AND ((@iVehicleType='2-Wheeler' AND SwayamsevakOtherInfo.Has2WVehicle=1)
			OR (@iVehicleType='3-Wheeler' AND SwayamsevakOtherInfo.Has3WVehicle=1)
			OR (@iVehicleType='4-Wheeler' AND SwayamsevakOtherInfo.Has4WVehicle=1)
			OR @iVehicleType IS NULL)
		AND ((SwayamsevakOtherInfo.HasVehicleDriver=1 AND @iHasDriver=1) OR ISNULL(@iHasDriver,0)=0)
		AND ((@iSanghaShikshanCode LIKE 'Praathamik%' AND ISNULL(SwayamsevakSanghaShikshan.PrathamVarshaYear,0)=0 
				AND(SwayamsevakSanghaShikshan.PraathamikYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode LIKE 'Pratham%' AND ISNULL(SwayamsevakSanghaShikshan.DwitiyaVarshaYear,0)=0 
				AND (SwayamsevakSanghaShikshan.PrathamVarshaYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode LIKE 'Dwitiya%' AND ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)=0
				AND (SwayamsevakSanghaShikshan.DwitiyaVarshaYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode LIKE 'Trutiya%' 
				AND (SwayamsevakSanghaShikshan.TrutiyaVarshaYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode LIKE 'None%' AND ISNULL(SwayamsevakSanghaShikshan.PraathamikYear,0)=0 
				AND ISNULL(SwayamsevakSanghaShikshan.PrathamVarshaYear,0)=0
				AND ISNULL(SwayamsevakSanghaShikshan.DwitiyaVarshaYear,0)=0
				AND ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)=0)
			OR @iSanghaShikshanCode IS NULL)
		AND (ISNULL(@iHasBeenOTCShikshak,0)=0 OR ISNULL(SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak,0)>0 
			OR ISNULL(SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak,0)>0 
			OR ISNULL(SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak,0)>0
			OR ISNULL(SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak,0)>0)
		AND (EXISTS(SELECT 1 FROM SwayamsevakShaaririkVishay WITH(NOLOCK)
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=SwayamsevakShaaririkVishay.ShaaririkVishayID
			WHERE SwayamsevakShaaririkVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakShaaririkVishay.VishayFamiliarity=1
			AND @iMukhyaShaaririkVishayCodes LIKE CONCAT('%',StaticMaster.Code,'%') AND SwayamsevakShaaririkVishay.IsActive=1) 
			OR @iMukhyaShaaririkVishayCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakShaaririkVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=SwayamsevakShaaririkVishay.ShaaririkVishayID
			WHERE SwayamsevakShaaririkVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakShaaririkVishay.VishayFamiliarity=9
			AND @iAnyaShaaririkVishayCodes LIKE CONCAT('%',StaticMaster.Code,'%') AND SwayamsevakShaaririkVishay.IsActive=1) 
			OR @iAnyaShaaririkVishayCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=1
			AND @iPrathamVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%') AND SwayamsevakGhoshVishay.IsActive=1
			AND (SwayamsevakGhoshVishay.IsUnderstandLipi=@iIsUnderstandLipiPrathamVaadya OR @iIsUnderstandLipiPrathamVaadya IS NULL)
			AND (SwayamsevakGhoshVishay.RachanaaCount>=@iRachanaaCountPrathamVaadya OR @iRachanaaCountPrathamVaadya IS NULL)
			) 
			OR @iPrathamVaadyaCodes IS NULL)

		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=2
			AND @iDwitiyaVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%') AND SwayamsevakGhoshVishay.IsActive=1
			AND (SwayamsevakGhoshVishay.IsUnderstandLipi=@iIsUnderstandLipiDwitiyaVaadya OR @iIsUnderstandLipiDwitiyaVaadya IS NULL)
			AND (SwayamsevakGhoshVishay.RachanaaCount>=@iRachanaaCountDwitiyaVaadya OR @iRachanaaCountDwitiyaVaadya IS NULL)
			) 
			OR @iDwitiyaVaadyaCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=3
			AND @iTrutiyaVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%') AND SwayamsevakGhoshVishay.IsActive=1
			AND (SwayamsevakGhoshVishay.IsUnderstandLipi=@iIsUnderstandLipiTrutiyaVaadya OR @iIsUnderstandLipiTrutiyaVaadya IS NULL)
			AND (SwayamsevakGhoshVishay.RachanaaCount>=@iRachanaaCountTrutiyaVaadya OR @iRachanaaCountTrutiyaVaadya IS NULL)
			) 
			OR @iTrutiyaVaadyaCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=9
			AND @iAnyaVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%') AND SwayamsevakGhoshVishay.IsActive=1
			AND (SwayamsevakGhoshVishay.IsUnderstandLipi=@iIsUnderstandLipiAnyaVaadya OR @iIsUnderstandLipiAnyaVaadya IS NULL)
			AND (SwayamsevakGhoshVishay.RachanaaCount>=@iRachanaaCountAnyaVaadya OR @iRachanaaCountAnyaVaadya IS NULL)
			) 
			OR @iAnyaVaadyaCodes IS NULL)
		AND (SwayamsevakOccupation.OccupationCategoryID=@iOccupationCategoryID OR @iOccupationCategoryID IS NULL)

		AND (SwayamsevakOccupation.EducationUniversityID=@iEducationUniversityID OR @iEducationUniversityID IS NULL)
		AND (SwayamsevakOccupation.EducationUniversityName LIKE CONCAT('%',@iEducationUniversityName,'%') OR ISNULL(@iEducationUniversityName,'')='')
		AND (SwayamsevakOccupation.EducationInstitutionID=@iEducationInstitutionID OR @iEducationInstitutionID IS NULL)
		AND (SwayamsevakOccupation.EducationInstitutionName LIKE CONCAT('%',@iEducationInstitutionName,'%') OR ISNULL(@iEducationInstitutionName,'')='')
		AND (SwayamsevakOccupation.EducationProgramID=@iEducationProgramID OR @iEducationProgramID IS NULL)
		AND (SwayamsevakOccupation.EducationProgramName LIKE CONCAT('%',@iEducationProgramName,'%') OR ISNULL(@iEducationProgramName,'')='')
		AND (SwayamsevakOccupation.EducationCourseID=@iEducationCourseID OR @iEducationCourseID IS NULL)
		AND (SwayamsevakOccupation.EducationCourseName LIKE CONCAT('%',@iEducationCourseName,'%') OR ISNULL(@iEducationCourseName,'')='')
		AND (SwayamsevakOccupation.EducationStandardID=@iEducationStandardID OR @iEducationStandardID IS NULL)
		AND (SwayamsevakOccupation.EducationStandardName LIKE CONCAT('%',@iEducationStandardName,'%') OR ISNULL(@iEducationStandardName,'')='')

		AND (SwayamsevakOccupation.GovernmentDepartment LIKE CONCAT('%',@iGovernmentDepartment,'%') OR @iGovernmentDepartment IS NULL)
		AND (SwayamsevakOccupation.Designation LIKE CONCAT('%',@iDesignation,'%') OR @iDesignation IS NULL)
		AND (SwayamsevakOccupation.OfficeLocation LIKE CONCAT('%',@iOfficeLocation,'%') OR @iOfficeLocation IS NULL)
		AND (@iWeeklyOffDayIDs LIKE CONCAT('%',SwayamsevakOccupation.WeeklyOffDayIDs,'%') OR @iWeeklyOffDayIDs IS NULL)
		AND (SwayamsevakOccupation.OrganizationName LIKE CONCAT('%',@iOrganizationName,'%') OR @iOrganizationName IS NULL)
		AND (SwayamsevakOccupation.IndustryVertical LIKE CONCAT('%',@iIndustryVertical,'%') OR @iIndustryVertical IS NULL)
		AND (SwayamsevakOccupation.OrganizationAtRetirement LIKE CONCAT('%',@iOrganizationAtRetirement,'%') OR @iOrganizationAtRetirement IS NULL)
		AND (SwayamsevakOccupation.DesignationAtRetirement LIKE CONCAT('%',@iDesignationAtRetirement,'%') OR @iDesignationAtRetirement IS NULL)
		AND (SwayamsevakOccupation.DepartmentAtRetirement LIKE CONCAT('%',@iDepartmentAtRetirement,'%') OR @iDepartmentAtRetirement IS NULL)

		/*AND (DaayitvaMaster.DaayitvaForID=@iDaayitvaForID OR @iDaayitvaForID IS NULL)
		AND (DaayitvaMaster.DaayitvaID=@iDaayitvaID OR @iDaayitvaID IS NULL)
		AND (SwayamsevakDaayitva.LevelID=@iDaayitvaLevelID OR @iDaayitvaLevelID IS NULL)
		AND (SwayamsevakDaayitva.DaayitvaGeoUnitID=@iDaayitvaGeoUnitID OR @iDaayitvaGeoUnitID IS NULL)
		*/
		AND (ISNULL(@iIsNoDaayitva,0)=0 
			OR (@iIsNoDaayitva=1 AND SwayamsevakDaayitva.SwayamsevakDaayitvaID IS NULL 
				AND SwayamsevakOtherDaayitva.SwayamsevakOtherDaayitvaID IS NULL))
		AND (ISNULL(@iIsPravaasi,0)=0
			oR (@iIsPravaasi=1 AND ISNULL(DaayitvaMaster.IsPravaasiDaayitva,0)=1))
		AND (
			@iDaayitvaForID IS NULL OR
			(
				@iDaayitvaForID IN (@I_DaayitvaForIDSangha,@I_DaayitvaForIDGatividhi,@I_DaayitvaForIDAayaam) 
				AND DaayitvaMaster.DaayitvaForID=@iDaayitvaForID
				AND (DaayitvaMaster.DaayitvaID=@iDaayitvaID OR @iDaayitvaID IS NULL)
				AND (SwayamsevakDaayitva.LevelID=@iDaayitvaLevelID OR @iDaayitvaLevelID IS NULL)
				AND (SwayamsevakDaayitva.DaayitvaGeoUnitID=@iDaayitvaGeoUnitID OR @iDaayitvaGeoUnitID IS NULL)
			) OR
			(
				@iDaayitvaForID IN (@I_DaayitvaForIDSanghaPrerit) 
				AND SwayamsevakOtherDaayitva.SwayamsevakOtherDaayitvaID IS NOT NULL
				AND SwayamsevakOtherDaayitva.SanghaPreritSansthaaID IS NOT NULL
				AND (SwayamsevakOtherDaayitva.SanghaPreritSansthaaID=@iSanghaPreritSansthaaID OR @iSanghaPreritSansthaaID IS NULL)
			) OR
			(
				@iDaayitvaForID IN (@I_DaayitvaForIDSocialOrg) 
				AND SwayamsevakOtherDaayitva.SwayamsevakOtherDaayitvaID IS NOT NULL
				AND SwayamsevakOtherDaayitva.SocialOrganizationName IS NOT NULL
				AND (SwayamsevakOtherDaayitva.SocialOrganizationName=@iSocialOrganizationName OR @iSocialOrganizationName IS NULL)
			)
		)

		AND (SwayamsevakMaster.FullName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR SwayamsevakMaster.MobileNumber LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentKshetra.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentPraant.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentMahaanagar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentVibhaag.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentBhaag.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentNagar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentUpaNagar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentShahar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentMandal.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentGraam.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentVasti.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR GUM.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR DaayitvaMaster.DaayitvaName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ISNULL(@iSearchCriteria,'')='' )
	ORDER BY (CASE WHEN @iSortOrder='FullName' THEN SwayamsevakMaster.FullName 
		WHEN @iSortOrder='SwayamsevakID' THEN RIGHT('000000' + CONVERT(NVARCHAR,SwayamsevakMaster.SwayamsevakID), 6) END);
            
            
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 26-08-2021
-- Description:	For Deleting Swayamsevak Record
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSwayamsevakDataForApp]
	@iSwayamsevakID INT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY

		DELETE FROM AddressMaster WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakShaaririkVishay WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakSanghaShikshan WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakOtherInfo WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakOtherDaayitva WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakOccupation WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakGhoshVishay WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakDaayitva WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakCalendar WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SoochiSharing WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SoochiMember WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM SoochiMaster WHERE OwnerSwayamsevakID=@iSwayamsevakID
		DELETE FROM SwayamsevakTransfer WHERE SwayamsevakID=@iSwayamsevakID
		DELETE FROM EventApekshitSwayamsevak WHERE SwayamsevakID=@iSwayamsevakID

		UPDATE SwayamsevakMaster SET IsActive=0, CanUseApp=0 WHERE SwayamsevakID=@iSwayamsevakID

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakDetailsForApp]
	@iAppUserID INT
	,@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	DECLARE @PraantID INT, @PrefLangID INT, @Marathi INT, @Hindi INT
	SELECT @PraantID=PraantID, @PrefLangID=PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) 
	WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT 
		/* Basic INfo */
		SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakMaster.LinkedGeoUnitID
		,(CASE WHEN @PrefLangID=@Marathi THEN LinkedGeo.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN LinkedGeo.GeoUnitNameHindi
			ELSE LinkedGeo.GeoUnitName END) AS LinkedGeoUnitName
		,SwayamsevakMaster.LinkedShaakhaaID
		,LinkedShaakhaa.GeoUnitName AS LinkedShaakhaaName
		,SwayamsevakMaster.PreferredLanguageID
		,(CASE WHEN @PrefLangID=@Marathi THEN PrefLanguage.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN PrefLanguage.CodeForDisplayHindi
			ELSE PrefLanguage.CodeForDisplay END) AS PreferredLanguageCode
		,SwayamsevakMaster.CanUseApp

		/* Other Info */
		,SwayamsevakOtherInfo.SwayamsevakOtherInfoID
		,SwayamsevakOtherInfo.BloodGroupID
		,(CASE WHEN @PrefLangID=@Marathi THEN BloodGroup.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN BloodGroup.CodeForDisplayHindi
			ELSE BloodGroup.CodeForDisplay END) AS BloodGroupCode
		,SwayamsevakOtherInfo.MotherTongueID
		,SwayamsevakOtherInfo.MotherTongueCode
		,SwayamsevakOtherInfo.BirthDate
		,SwayamsevakOtherInfo.SanghaPraveshYear
		,SwayamsevakOtherInfo.FacebookUsage
		,SwayamsevakOtherInfo.TwitterUsage
		,SwayamsevakOtherInfo.InstagramUsage
		,SwayamsevakOtherInfo.KooUsage
		,SwayamsevakOtherInfo.IsPratidnyit
		,SwayamsevakOtherInfo.PratidnyaYear
		,SwayamsevakOtherInfo.IsGanaveshComplete
		,SwayamsevakOtherInfo.HasCap
		,SwayamsevakOtherInfo.HasShirt
		,SwayamsevakOtherInfo.HasPant
		,SwayamsevakOtherInfo.HasBelt
		,SwayamsevakOtherInfo.HasShoes
		,SwayamsevakOtherInfo.HasSocks
		,SwayamsevakOtherInfo.HasDanda

		,SwayamsevakOtherInfo.HasShaakhaaSanchaalanExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.ShaakhaaExperienceYearID
		,Experience.CodeForDisplay AS ShaakhaaExperienceYearCode
		,SwayamsevakOtherInfo.HasShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience

		,SwayamsevakOtherInfo.Has2WVehicle
		,SwayamsevakOtherInfo.Has3WVehicle
		,SwayamsevakOtherInfo.Has4WVehicle
		,SwayamsevakOtherInfo.HasVehicleDriver
		,SwayamsevakOtherInfo.AreaOfInterestIDs
		,SwayamsevakOtherInfo.AreaOfExpertiseIDs
		,SwayamsevakOtherInfo.SecondaryMobileNumber
		,SwayamsevakOtherInfo.OfficePhoneNumber
		,SwayamsevakOtherInfo.HomePhoneNumber
		,SwayamsevakOtherInfo.WhatsAppNumber
		,SwayamsevakOtherInfo.SecondaryEmail
		,SwayamsevakOtherInfo.FacebookPage
		,SwayamsevakOtherInfo.TwitterHandle
		,SwayamsevakOtherInfo.InstagramHandle
		,SwayamsevakOtherInfo.KooHandle

		,SwayamsevakOtherInfo.MaxDaayitva
		,SwayamsevakOtherInfo.HasBeenVistaarak
		,SwayamsevakOtherInfo.HasBeenPrachaarak
		,SwayamsevakOtherInfo.VistaarakWeekCount
		,SwayamsevakOtherInfo.VistaarakMonthCount
		,SwayamsevakOtherInfo.VistaarakYearCount
		,SwayamsevakOtherInfo.PrachaarakYearCount

		/* Address */
		,AddressMaster.AddressID
		,AddressMaster.CurrentAddressLine1
		,AddressMaster.CurrentAddressLine2
		,AddressMaster.CurrentGraamName
		,AddressMaster.CurrentPostOffice
		,AddressMaster.CurrentDistrictID
		,(CASE WHEN @PrefLangID=@Marathi THEN CurrentDistrict.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN CurrentDistrict.DistrictNameHindi
			ELSE CurrentDistrict.DistrictName END) AS CurrentDistrictName
		,AddressMaster.CurrentPinCode
		,AddressMaster.CurrentStateID
		,(CASE WHEN @PrefLangID=@Marathi THEN CurrentState.StateNameMarathi
			WHEN @PrefLangID=@Hindi THEN CurrentState.StateNameHindi
			ELSE CurrentState.StateName END) AS CurrentStateName
		,AddressMaster.PermanentAddressLine1
		,AddressMaster.PermanentAddressLine2
		,AddressMaster.PermanentGraamName
		,AddressMaster.PermanentPostOffice
		,AddressMaster.PermanentDistrictID
		,(CASE WHEN @PrefLangID=@Marathi THEN PermanentDistrict.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN PermanentDistrict.DistrictNameHindi
			ELSE PermanentDistrict.DistrictName END) AS PermanentDistrictName
		,AddressMaster.PermanentPinCode
		,AddressMaster.PermanentStateID
		,(CASE WHEN @PrefLangID=@Marathi THEN PermanentState.StateNameMarathi
			WHEN @PrefLangID=@Hindi THEN PermanentState.StateNameHindi
			ELSE PermanentState.StateName END) AS PermanentStateName

		/* Sangha Shikshan */
		,SwayamsevakSanghaShikshan.SwayamsevakSanghaShikshanID
		,SwayamsevakSanghaShikshan.PraathamikYear
		,SwayamsevakSanghaShikshan.PrathamVarshaYear
		,SwayamsevakSanghaShikshan.DwitiyaVarshaYear
		,SwayamsevakSanghaShikshan.TrutiyaVarshaYear
		,SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak
		,SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak

		/* Occupation */
		,SwayamsevakOccupation.SwayamsevakOccupationID
		,SwayamsevakOccupation.OccupationCategoryID
		,OccupationCategory.CodeForDisplay AS OccupationCategoryCode

		,SwayamsevakOccupation.EducationUniversityID
		,SwayamsevakOccupation.EducationUniversityName
		,SwayamsevakOccupation.EducationInstitutionID
		,SwayamsevakOccupation.EducationInstitutionName
		,SwayamsevakOccupation.EducationProgramID
		,SwayamsevakOccupation.EducationProgramName
		/*,EducationProgram.CodeForDisplay AS EducationProgramName*/
		,SwayamsevakOccupation.EducationStandardID
		,SwayamsevakOccupation.EducationStandardName
		,SwayamsevakOccupation.EducationCourseID
		,SwayamsevakOccupation.EducationCourseName

		/*,EducationStandard.CodeForDisplay AS EducationStandardCode*/
		,SwayamsevakOccupation.EducationExpectedCompletionYear
		,SwayamsevakOccupation.SchoolJuniorCollegeName
		,SwayamsevakOccupation.JuniorCollegeProgramName
		,SwayamsevakOccupation.GovernmentDepartment
		,SwayamsevakOccupation.Designation
		,SwayamsevakOccupation.OfficeLocation
		,SwayamsevakOccupation.WeeklyOffDayIDs
		,SwayamsevakOccupation.WeeklyOffCycleID
		,SwayamsevakOccupation.IsShiftDuty
		,SwayamsevakOccupation.OfficeTimingFrom
		,SwayamsevakOccupation.OfficeTimingTo
		,SwayamsevakOccupation.IndustryVertical
		,SwayamsevakOccupation.OrganizationName
		,SwayamsevakOccupation.OrganizationAtRetirement
		,SwayamsevakOccupation.DesignationAtRetirement
		,SwayamsevakOccupation.DepartmentAtRetirement
		,SwayamsevakOccupation.Education

		/* Current Daayitva */
		,SwayamsevakDaayitva.SwayamsevakDaayitvaID
		,SwayamsevakDaayitva.DaayitvaID
		,(CASE WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
			WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,SwayamsevakDaayitva.LevelID
		,(CASE WHEN @PrefLangID=@Marathi THEN LevelMaster.LevelMarathi
			WHEN @PrefLangID=@Hindi THEN LevelMaster.LevelHindi
			ELSE LevelMaster.LevelEnglish END) AS LevelName
		,SwayamsevakDaayitva.DaayitvaGeoUnitID
		,(CASE WHEN @PrefLangID=@Marathi THEN GeoUnitMaster.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN GeoUnitMaster.GeoUnitNameHindi
			ELSE GeoUnitMaster.GeoUnitName END) AS DaayitvaGeoUnitName
		,SwayamsevakDaayitva.GatividhiID
		,(CASE WHEN @PrefLangID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
			WHEN @PrefLangID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
			ELSE GatividhiMaster.GatividhiNameEnglish END) AS GatividhiName
		,SwayamsevakDaayitva.AayaamID
		,(CASE WHEN @PrefLangID=@Marathi THEN AayaamMaster.AayaamNameMarathi
			WHEN @PrefLangID=@Hindi THEN AayaamMaster.AayaamNameHindi
			ELSE AayaamMaster.AayaamNameEnglish END) AS AayaamName
		,SwayamsevakDaayitva.StartYear
		,SwayamsevakDaayitva.IsCurrent

	FROM SwayamsevakMaster WITH(NOLOCK)
	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakOtherInfo.IsActive=1
	LEFT JOIN AddressMaster WITH(NOLOCK) ON AddressMaster.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND AddressMaster.IsActive=1
	LEFT JOIN SwayamsevakSanghaShikshan WITH(NOLOCK) ON SwayamsevakSanghaShikshan.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakSanghaShikshan.IsActive=1
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakOccupation.IsActive=1
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakDaayitva.IsCurrent=1
		AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID AND DaayitvaMaster.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID AND LevelMaster.IsActive=1
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID AND GatividhiMaster.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID AND AayaamMaster.IsActive=1
	LEFT JOIN StateMaster CurrentState WITH(NOLOCK) ON CurrentState.StateID=AddressMaster.CurrentStateID AND CurrentState.IsActive=1
	LEFT JOIN StateMaster PermanentState WITH(NOLOCK) ON PermanentState.StateID=AddressMaster.PermanentStateID AND PermanentState.IsActive=1
	LEFT JOIN DistrictMaster CurrentDistrict WITH(NOLOCK) ON CurrentDistrict.DistrictID=AddressMaster.CurrentDistrictID AND CurrentDistrict.IsActive=1
	LEFT JOIN DistrictMaster PermanentDistrict WITH(NOLOCK) ON PermanentDistrict.DistrictID=AddressMaster.PermanentDistrictID AND PermanentDistrict.IsActive=1

	LEFT JOIN GeoUnitMaster LinkedGeo WITH(NOLOCK) ON LinkedGeo.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN GeoUnitMaster LinkedShaakhaa WITH(NOLOCK) ON LinkedShaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
	LEFT JOIN StaticMaster BloodGroup WITH(NOLOCK) ON BloodGroup.StaticID=SwayamsevakOtherInfo.BloodGroupID
	LEFT JOIN StaticMaster Experience WITH(NOLOCK) ON Experience.StaticID=SwayamsevakOtherInfo.ShaakhaaExperienceYearID
	LEFT JOIN StaticMaster OccupationCategory WITH(NOLOCK) ON OccupationCategory.StaticID=SwayamsevakOccupation.OccupationCategoryID
	/*LEFT JOIN StaticMaster EducationStandard WITH(NOLOCK) ON EducationStandard.StaticID=SwayamsevakOccupation.EducationStandardID*/
	/*LEFT JOIN StaticMaster EducationProgram WITH(NOLOCK) ON EducationProgram.StaticID=SwayamsevakOccupation.EducationProgramID*/

	WHERE SwayamsevakMaster.SwayamsevakID=@iSwayamsevakID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Details
-- ======================================================
ALTER PROCEDURE [dbo].[spSwayamsevakExportForApp]
	@iAppUserID INT=NULL
	,@iSearchCriteria NVARCHAR(50)=NULL
	,@iBloodGroupID INT=NULL
	,@iMotherTongueID INT=NULL
	,@iShaakhaaExperienceYearID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iIsPratidnyit BIT=NULL
	,@iPratidnyaYear INT=NULL
	,@iIsGanaveshComplete BIT=NULL
	,@iNoCap BIT=NULL
	,@iNoShirt BIT=NULL
	,@iNoPant BIT=NULL
	,@iNoBelt BIT=NULL
	,@iNoShoes BIT=NULL
	,@iNoSocks BIT=NULL
	,@iNoDanda BIT=NULL
	,@iVehicleType NVARCHAR(10)=NULL
	,@iHasDriver BIT=NULL
	,@iSanghaShikshanCode NVARCHAR(15)=NULL
	,@iSanghaShikshanYearFrom INT=NULL
	,@iSanghaShikshanYearTo INT=NULL
	,@iHasBeenOTCShikshak BIT=NULL
	,@iMukhyaShaaririkVishayCodes NVARCHAR(70)=NULL
	,@iAnyaShaaririkVishayCodes NVARCHAR(70)=NULL
	,@iPrathamVaadyaCodes NVARCHAR(70)=NULL
	,@iDwitiyaVaadyaCodes NVARCHAR(70)=NULL
	,@iTrutiyaVaadyaCodes NVARCHAR(70)=NULL
	,@iAnyaVaadyaCodes NVARCHAR(70)=NULL
	
	,@iIsUnderstandLipiPrathamVaadya BIT=NULL
	,@iIsUnderstandLipiDwitiyaVaadya BIT=NULL
	,@iIsUnderstandLipiTrutiyaVaadya BIT=NULL
	,@iIsUnderstandLipiAnyaVaadya BIT=NULL
	,@iRachanaaCountPrathamVaadya INT=NULL
	,@iRachanaaCountDwitiyaVaadya INT=NULL
	,@iRachanaaCountTrutiyaVaadya INT=NULL
	,@iRachanaaCountAnyaVaadya INT=NULL

	,@iOccupationCategoryID INT=NULL

	,@iEducationUniversityID INT=NULL
	,@iEducationUniversityName NVARCHAR(50)=NULL
	,@iEducationInstitutionID INT=NULL
	,@iEducationInstitutionName NVARCHAR(50)=NULL
	,@iEducationProgramID INT=NULL
	,@iEducationProgramName NVARCHAR(50)=NULL
	,@iEducationCourseID INT=NULL
	,@iEducationCourseName NVARCHAR(50)=NULL
	,@iEducationStandardID INT=NULL
	,@iEducationStandardName NVARCHAR(50)=NULL

	,@iGovernmentDepartment NVARCHAR(50)=NULL
	,@iDesignation NVARCHAR(50)=NULL
	,@iOfficeLocation NVARCHAR(50)=NULL
	,@iWeeklyOffDayIDs NVARCHAR(50)=NULL
	,@iOrganizationName NVARCHAR(50)=NULL
	,@iIndustryVertical NVARCHAR(50)=NULL
	,@iOrganizationAtRetirement NVARCHAR(50)=NULL
	,@iDesignationAtRetirement NVARCHAR(50)=NULL
	,@iDepartmentAtRetirement NVARCHAR(50)=NULL
	,@iDaayitvaForID INT=NULL
	,@iDaayitvaID INT=NULL
	,@iDaayitvaLevelID INT=NULL
	,@iDaayitvaGeoUnitID INT=NULL
	,@iIsNoDaayitva BIT=NULL
	,@iIsPravaasi BIT=NULL
	,@iSanghaPreritSansthaaID INT=NULL
	,@iSocialOrganizationName NVARCHAR(100)=NULL
	,@iSortOrder NVARCHAR(50)=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iMyDaayitvaGeoUnitID INT, @iDandaVishayID INT, @iNiyuddhaVishayID INT, @iYogaasanVishayID INT;
	DECLARE @iYogaChaapVishayID INT, @iPadaVinyaasVishayID INT, @iDandaYuddhaVishayID INT, @iVanshiVishayID INT, @iAanakVishayID INT, @iVenuVishayID INT;
	DECLARE @iShankhaVishayID INT, @iNaagaangaVishayID INT, @iTuryaVishayID INT, @iSwaradaVishayID INT, @iGomukhaVishayID INT;
	DECLARE @iMyDaayitvaLevelName NVARCHAR(20), @PrefLangID INT, @Marathi INT, @Hindi INT;
    
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iDandaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code='Danda');
	SET @iNiyuddhaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code='Niyuddha');
	SET @iYogaasanVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code='Yogaasan');
	SET @iYogaChaapVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code='YogaChaap');
	SET @iPadaVinyaasVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code='PadaVinyaas');
	SET @iDandaYuddhaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code='DandaYuddha');

	SET @iVanshiVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Vanshi');
	SET @iVenuVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Venu');
	SET @iAanakVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Aanak');
	SET @iShankhaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Shankha');
	SET @iNaagaangaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Naagaanga');
	SET @iTuryaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Turya');
	SET @iSwaradaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Swarada');
	SET @iGomukhaVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code='Gomukha');

	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);

	SELECT @iMyDaayitvaLevelName=LevelName, @iMyDaayitvaGeoUnitID=DaayitvaGeoUnitID FROM SwayamsevakDaayitva WITH(NOLOCK) 
		INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1;
	--SET @iMyDaayitvaGeoUnitID=(SELECT DaayitvaGeoUnitID FROM WITH(NOLOCK) SwayamsevakDaayitva WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
	--	AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1);

	IF ISNULL(@iSortOrder,'')='' 
	BEGIN
		SET @iSortOrder='FullName';
	END

	SELECT DISTINCT 
		/* Basic INfo */
		SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakMaster.LinkedGeoUnitID
		,LinkedGeo.GeoUnitName AS LinkedGeoUnitName
		,SwayamsevakMaster.LinkedShaakhaaID
		,LinkedShaakhaa.GeoUnitName AS LinkedShaakhaaName
		,SwayamsevakMaster.PreferredLanguageID
		,PrefLanguage.Code AS PreferredLanguageCode
		,SwayamsevakMaster.CanUseApp

		/* Other Info */
		,SwayamsevakOtherInfo.SwayamsevakOtherInfoID
		,SwayamsevakOtherInfo.BloodGroupID
		,BloodGroup.CodeForDisplay AS BloodGroupCode
		,SwayamsevakOtherInfo.MotherTongueID
		,SwayamsevakOtherInfo.MotherTongueCode
		,SwayamsevakOtherInfo.BirthDate
		,SwayamsevakOtherInfo.SanghaPraveshYear
		,SwayamsevakOtherInfo.FacebookUsage
		,SwayamsevakOtherInfo.TwitterUsage
		,SwayamsevakOtherInfo.InstagramUsage
		,SwayamsevakOtherInfo.KooUsage
		,SwayamsevakOtherInfo.IsPratidnyit
		,SwayamsevakOtherInfo.PratidnyaYear
		,SwayamsevakOtherInfo.IsGanaveshComplete
		,SwayamsevakOtherInfo.HasCap
		,SwayamsevakOtherInfo.HasShirt
		,SwayamsevakOtherInfo.HasPant
		,SwayamsevakOtherInfo.HasBelt
		,SwayamsevakOtherInfo.HasShoes
		,SwayamsevakOtherInfo.HasSocks
		,SwayamsevakOtherInfo.HasDanda

		,SwayamsevakOtherInfo.HasShaakhaaSanchaalanExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.ShaakhaaExperienceYearID
		,Experience.CodeForDisplay AS ShaakhaaExperienceYearCode
		,SwayamsevakOtherInfo.HasShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience

		,SwayamsevakOtherInfo.Has2WVehicle
		,SwayamsevakOtherInfo.Has3WVehicle
		,SwayamsevakOtherInfo.Has4WVehicle
		,SwayamsevakOtherInfo.HasVehicleDriver
		,SwayamsevakOtherInfo.AreaOfInterestIDs
		,SwayamsevakOtherInfo.AreaOfExpertiseIDs
		,SwayamsevakOtherInfo.SecondaryMobileNumber
		,SwayamsevakOtherInfo.OfficePhoneNumber
		,SwayamsevakOtherInfo.HomePhoneNumber
		,SwayamsevakOtherInfo.WhatsAppNumber
		,SwayamsevakOtherInfo.SecondaryEmail
		,SwayamsevakOtherInfo.FacebookPage
		,SwayamsevakOtherInfo.TwitterHandle
		,SwayamsevakOtherInfo.InstagramHandle
		,SwayamsevakOtherInfo.KooHandle

		,SwayamsevakOtherInfo.MaxDaayitva
		,SwayamsevakOtherInfo.HasBeenVistaarak
		,SwayamsevakOtherInfo.HasBeenPrachaarak
		,SwayamsevakOtherInfo.VistaarakWeekCount
		,SwayamsevakOtherInfo.VistaarakMonthCount
		,SwayamsevakOtherInfo.VistaarakYearCount
		,SwayamsevakOtherInfo.PrachaarakYearCount

		/* Address */
		,AddressMaster.AddressID
		,AddressMaster.CurrentAddressLine1
		,AddressMaster.CurrentAddressLine2
		,AddressMaster.CurrentGraamName
		,AddressMaster.CurrentPostOffice
		,AddressMaster.CurrentDistrictID
		,(CASE WHEN @PrefLangID=@Marathi THEN CurrentDistrict.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN CurrentDistrict.DistrictNameHindi 
			ELSE CurrentDistrict.DistrictName END) AS CurrentDistrictName
		,AddressMaster.CurrentPinCode
		,AddressMaster.CurrentStateID
		,(CASE WHEN @PrefLangID=@Marathi THEN CurrentState.StateNameMarathi
			WHEN @PrefLangID=@Hindi THEN CurrentState.StateNameHindi
			ELSE CurrentState.StateName END) AS CurrentStateName
		,AddressMaster.PermanentAddressLine1
		,AddressMaster.PermanentAddressLine2
		,AddressMaster.PermanentGraamName
		,AddressMaster.PermanentPostOffice
		,AddressMaster.PermanentDistrictID
		,(CASE WHEN @PrefLangID=@Marathi THEN PermanentDistrict.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN PermanentDistrict.DistrictNameHindi
			ELSE PermanentDistrict.DistrictName END) AS PermanentDistrictName
		,AddressMaster.PermanentPinCode
		,AddressMaster.PermanentStateID
		,(CASE WHEN @PrefLangID=@Marathi THEN PermanentState.StateNameMarathi
			WHEN @PrefLangID=@Hindi THEN PermanentState.StateNameHindi
			ELSE PermanentState.StateName END) AS PermanentStateName

		/* Sangha Shikshan */
		,SwayamsevakSanghaShikshan.SwayamsevakSanghaShikshanID
		,SwayamsevakSanghaShikshan.PraathamikYear
		,SwayamsevakSanghaShikshan.PrathamVarshaYear
		,SwayamsevakSanghaShikshan.DwitiyaVarshaYear
		,SwayamsevakSanghaShikshan.TrutiyaVarshaYear
		,SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak
		,SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak

		/* Occupation */
		,SwayamsevakOccupation.SwayamsevakOccupationID
		,SwayamsevakOccupation.OccupationCategoryID
		,OccupationCategory.CodeForDisplay AS OccupationCategoryCode

		,SwayamsevakOccupation.EducationUniversityID
		,SwayamsevakOccupation.EducationUniversityName
		,SwayamsevakOccupation.EducationInstitutionID
		,SwayamsevakOccupation.EducationInstitutionName
		,SwayamsevakOccupation.EducationStandardID
		,SwayamsevakOccupation.EducationStandardName
		,SwayamsevakOccupation.EducationProgramID
		,SwayamsevakOccupation.EducationProgramName
		,SwayamsevakOccupation.EducationCourseID
		,SwayamsevakOccupation.EducationCourseName

		/*,EducationProgram.CodeForDisplay AS EducationProgramName*/
		/*,EducationStandard.CodeForDisplay AS EducationStandardCode*/
		,SwayamsevakOccupation.EducationExpectedCompletionYear
		,SwayamsevakOccupation.SchoolJuniorCollegeName
		,SwayamsevakOccupation.JuniorCollegeProgramName
		,SwayamsevakOccupation.GovernmentDepartment
		,SwayamsevakOccupation.Designation
		,SwayamsevakOccupation.OfficeLocation
		,SwayamsevakOccupation.WeeklyOffDayIDs
		,SwayamsevakOccupation.WeeklyOffCycleID
		,SwayamsevakOccupation.IsShiftDuty
		,SwayamsevakOccupation.OfficeTimingFrom
		,SwayamsevakOccupation.OfficeTimingTo
		,SwayamsevakOccupation.IndustryVertical
		,SwayamsevakOccupation.OrganizationName
		,SwayamsevakOccupation.OrganizationAtRetirement
		,SwayamsevakOccupation.DesignationAtRetirement
		,SwayamsevakOccupation.DepartmentAtRetirement
		,SwayamsevakOccupation.Education

		/* Shaaririk Vishay */
		,(CASE WHEN DandaVishay.VishayFamiliarity IS NULL THEN '' WHEN DandaVishay.VishayFamiliarity=1 THEN 'Mukhya' ELSE 'Anya' END) 
			AS DandaFamiliarity
		,(CASE WHEN NiyuddhaVishay.VishayFamiliarity IS NULL THEN '' WHEN NiyuddhaVishay.VishayFamiliarity=1 THEN 'Mukhya' ELSE 'Anya' END) 
			AS NiyuddhaFamiliarity
		,(CASE WHEN YogaasanVishay.VishayFamiliarity IS NULL THEN '' WHEN YogaasanVishay.VishayFamiliarity=1 THEN 'Mukhya' ELSE 'Anya' END) 
			AS YogaasanFamiliarity
		,(CASE WHEN YogaChaapVishay.VishayFamiliarity IS NULL THEN '' WHEN YogaChaapVishay.VishayFamiliarity=1 THEN 'Mukhya' ELSE 'Anya' END) 
			AS YogaChaapFamiliarity
		,(CASE WHEN PadaVinyaasVishay.VishayFamiliarity IS NULL THEN '' WHEN PadaVinyaasVishay.VishayFamiliarity=1 THEN 'Mukhya' ELSE 'Anya' END) 
			AS PadaVinyaasFamiliarity
		,(CASE WHEN DandaYuddhaVishay.VishayFamiliarity IS NULL THEN '' WHEN DandaYuddhaVishay.VishayFamiliarity=1 THEN 'Mukhya' ELSE 'Anya' END) 
			AS DandaYuddhaFamiliarity

		/* Ghosh Vishay */
		,(CASE WHEN VanshiVishay.VaadyaFamiliarity IS NULL THEN '' WHEN VanshiVishay.VaadyaFamiliarity=1 THEN 'Pratham' 
			WHEN VanshiVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN VanshiVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS VanshiFamiliarity
		,VanshiVishay.RachanaaCount AS VanshiRachanaaCount
		,VanshiVishay.IsUnderstandLipi AS VanshiIsUnderstandLipi
		,(CASE WHEN VenuVishay.VaadyaFamiliarity IS NULL THEN '' WHEN VenuVishay.VaadyaFamiliarity=1 THEN 'Pratham'
			WHEN VenuVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN VenuVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS VenuFamiliarity
		,VenuVishay.RachanaaCount AS VenuRachanaaCount
		,VenuVishay.IsUnderstandLipi AS VenuIsUnderstandLipi
		,(CASE WHEN AanakVishay.VaadyaFamiliarity IS NULL THEN '' WHEN AanakVishay.VaadyaFamiliarity=1 THEN 'Pratham'
			WHEN AanakVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN AanakVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS AanakFamiliarity
		,AanakVishay.RachanaaCount AS AanakRachanaaCount
		,AanakVishay.IsUnderstandLipi AS AanakIsUnderstandLipi
		,(CASE WHEN ShankhaVishay.VaadyaFamiliarity IS NULL THEN '' WHEN ShankhaVishay.VaadyaFamiliarity=1 THEN 'Pratham'
			WHEN ShankhaVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN ShankhaVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS ShankhaFamiliarity
		,ShankhaVishay.RachanaaCount AS ShankhaRachanaaCount
		,ShankhaVishay.IsUnderstandLipi AS ShankhaIsUnderstandLipi
		,(CASE WHEN NaagaangaVishay.VaadyaFamiliarity IS NULL THEN '' WHEN NaagaangaVishay.VaadyaFamiliarity=1 THEN 'Pratham'
			WHEN NaagaangaVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN NaagaangaVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END)
			AS NaagaangaFamiliarity
		,NaagaangaVishay.RachanaaCount AS NaagaangaRachanaaCount
		,NaagaangaVishay.IsUnderstandLipi AS NaagaangaIsUnderstandLipi
		,(CASE WHEN TuryaVishay.VaadyaFamiliarity IS NULL THEN '' WHEN TuryaVishay.VaadyaFamiliarity=1 THEN 'Pratham' 
			WHEN TuryaVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN TuryaVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS TuryaFamiliarity
		,TuryaVishay.RachanaaCount AS TuryaRachanaaCount
		,TuryaVishay.IsUnderstandLipi AS TuryaIsUnderstandLipi
		,(CASE WHEN SwaradaVishay.VaadyaFamiliarity IS NULL THEN '' WHEN SwaradaVishay.VaadyaFamiliarity=1 THEN 'Pratham'
			WHEN SwaradaVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN SwaradaVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS SwaradaFamiliarity
		,SwaradaVishay.RachanaaCount AS SwaradaRachanaaCount
		,SwaradaVishay.IsUnderstandLipi AS SwaradaIsUnderstandLipi
		,(CASE WHEN GomukhaVishay.VaadyaFamiliarity IS NULL THEN '' WHEN GomukhaVishay.VaadyaFamiliarity=1 THEN 'Pratham'
			WHEN GomukhaVishay.VaadyaFamiliarity=2 THEN 'Dwitiya' WHEN GomukhaVishay.VaadyaFamiliarity=3 THEN 'Trutiya' ELSE 'Anya' END) 
			AS GomukhaFamiliarity
		,GomukhaVishay.RachanaaCount AS GomukhaRachanaaCount
		,GomukhaVishay.IsUnderstandLipi AS GomukhaIsUnderstandLipi
		
		/* Current Daayitva */
		,SwayamsevakDaayitva.SwayamsevakDaayitvaID
		,SwayamsevakDaayitva.DaayitvaID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
			WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,SwayamsevakDaayitva.LevelID
		,(CASE WHEN @PrefLangID=@Hindi THEN LevelMaster.LevelHindi
			WHEN @PrefLangID=@Marathi THEN LevelMaster.LevelMarathi
			ELSE LevelMaster.LevelEnglish END) AS LevelName
		,SwayamsevakDaayitva.DaayitvaGeoUnitID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaGeoUnit.GeoUnitNameHindi
			WHEN @PrefLangID=@Marathi THEN DaayitvaGeoUnit.GeoUnitNameMarathi
			ELSE DaayitvaGeoUnit.GeoUnitName END) AS DaayitvaGeoUnitName
		,SwayamsevakDaayitva.GatividhiID
		--,GatividhiMaster.GatividhiName
		,(CASE WHEN @PrefLangID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
				WHEN @PrefLangID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
				ELSE GatividhiMaster.GatividhiName END) AS GatividhiName

		,SwayamsevakDaayitva.AayaamID
		--,AayaamMaster.AayaamName
		,(CASE WHEN @PrefLangID=@Hindi THEN AayaamMaster.AayaamNameHindi
				WHEN @PrefLangID=@Marathi THEN AayaamMaster.AayaamNameMarathi
				ELSE AayaamMaster.AayaamName END) AS AayaamName

		,SwayamsevakDaayitva.StartYear
		,SwayamsevakDaayitva.IsCurrent
		, CASE WHEN @iSortOrder='FullName' THEN SwayamsevakMaster.FullName 
		WHEN @iSortOrder='SwayamsevakID' THEN RIGHT('000000' + CONVERT(NVARCHAR(8),SwayamsevakMaster.SwayamsevakID,2), 8) END AS SortedBy
	FROM GeoUnitMaster GUM WITH(NOLOCK) 
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.LinkedGeoUnitID=GUM.GeoUnitID OR SwayamsevakMaster.LinkedShaakhaaID=GUM.GeoUnitID
	LEFT JOIN GeoUnitMaster LinkedGeo WITH(NOLOCK) ON LinkedGeo.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN GeoUnitMaster LinkedShaakhaa WITH(NOLOCK) ON LinkedShaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster DaayitvaGeoUnit WITH(NOLOCK) ON DaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID AND DaayitvaGeoUnit.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID AND DaayitvaMaster.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID AND LevelMaster.IsActive=1
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID AND GatividhiMaster.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID AND AayaamMaster.IsActive=1
	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakOtherInfo.IsActive=1
	LEFT JOIN AddressMaster WITH(NOLOCK) ON AddressMaster.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND AddressMaster.IsActive=1
	LEFT JOIN SwayamsevakSanghaShikshan WITH(NOLOCK) ON SwayamsevakSanghaShikshan.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakSanghaShikshan.IsActive=1
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakOccupation.IsActive=1
	LEFT JOIN StateMaster CurrentState WITH(NOLOCK) ON CurrentState.StateID=AddressMaster.CurrentStateID AND CurrentState.IsActive=1
	LEFT JOIN StateMaster PermanentState WITH(NOLOCK) ON PermanentState.StateID=AddressMaster.PermanentStateID AND PermanentState.IsActive=1
	LEFT JOIN DistrictMaster CurrentDistrict WITH(NOLOCK) ON CurrentDistrict.DistrictID=AddressMaster.CurrentDistrictID AND CurrentDistrict.IsActive=1
	LEFT JOIN DistrictMaster PermanentDistrict WITH(NOLOCK) ON PermanentDistrict.DistrictID=AddressMaster.PermanentDistrictID AND PermanentDistrict.IsActive=1

	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
	LEFT JOIN StaticMaster BloodGroup WITH(NOLOCK) ON BloodGroup.StaticID=SwayamsevakOtherInfo.BloodGroupID
	LEFT JOIN StaticMaster Experience WITH(NOLOCK) ON Experience.StaticID=SwayamsevakOtherInfo.ShaakhaaExperienceYearID
	LEFT JOIN StaticMaster OccupationCategory WITH(NOLOCK) ON OccupationCategory.StaticID=SwayamsevakOccupation.OccupationCategoryID
	/*LEFT JOIN StaticMaster EducationStandard WITH(NOLOCK) ON EducationStandard.StaticID=SwayamsevakOccupation.EducationStandardID*/
	/*LEFT JOIN StaticMaster EducationProgram WITH(NOLOCK) ON EducationProgram.StaticID=SwayamsevakOccupation.EducationProgramID*/

	LEFT JOIN SwayamsevakShaaririkVishay DandaVishay WITH(NOLOCK) ON DandaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND DandaVishay.ShaaririkVishayID=@iDandaVishayID
	LEFT JOIN SwayamsevakShaaririkVishay NiyuddhaVishay WITH(NOLOCK) ON NiyuddhaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND NiyuddhaVishay.ShaaririkVishayID=@iNiyuddhaVishayID
	LEFT JOIN SwayamsevakShaaririkVishay YogaasanVishay WITH(NOLOCK) ON YogaasanVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND YogaasanVishay.ShaaririkVishayID=@iYogaasanVishayID
	LEFT JOIN SwayamsevakShaaririkVishay YogaChaapVishay WITH(NOLOCK) ON YogaChaapVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND YogaChaapVishay.ShaaririkVishayID=@iYogaChaapVishayID
	LEFT JOIN SwayamsevakShaaririkVishay PadaVinyaasVishay WITH(NOLOCK) ON PadaVinyaasVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND PadaVinyaasVishay.ShaaririkVishayID=@iPadaVinyaasVishayID
	LEFT JOIN SwayamsevakShaaririkVishay DandaYuddhaVishay WITH(NOLOCK) ON DandaYuddhaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND DandaYuddhaVishay.ShaaririkVishayID=@iDandaYuddhaVishayID

	LEFT JOIN SwayamsevakGhoshVishay VanshiVishay WITH(NOLOCK) ON VanshiVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND VanshiVishay.VaadyaID=@iVanshiVishayID
	LEFT JOIN SwayamsevakGhoshVishay VenuVishay WITH(NOLOCK) ON VenuVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND VenuVishay.VaadyaID=@iVenuVishayID
	LEFT JOIN SwayamsevakGhoshVishay AanakVishay WITH(NOLOCK) ON AanakVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND AanakVishay.VaadyaID=@iAanakVishayID
	LEFT JOIN SwayamsevakGhoshVishay ShankhaVishay WITH(NOLOCK) ON ShankhaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND ShankhaVishay.VaadyaID=@iShankhaVishayID
	LEFT JOIN SwayamsevakGhoshVishay NaagaangaVishay WITH(NOLOCK) ON NaagaangaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID 
		AND NaagaangaVishay.VaadyaID=@iNaagaangaVishayID
	LEFT JOIN SwayamsevakGhoshVishay TuryaVishay WITH(NOLOCK) ON TuryaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND TuryaVishay.VaadyaID=@iTuryaVishayID
	LEFT JOIN SwayamsevakGhoshVishay SwaradaVishay WITH(NOLOCK) ON SwaradaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwaradaVishay.VaadyaID=@iSwaradaVishayID
	LEFT JOIN SwayamsevakGhoshVishay GomukhaVishay WITH(NOLOCK) ON GomukhaVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND GomukhaVishay.VaadyaID=@iGomukhaVishayID

	LEFT JOIN GeoUnitMaster ParentKshetra WITH(NOLOCK) ON ParentKshetra.GeoUnitID=GUM.ParentKshetraID
	LEFT JOIN GeoUnitMaster ParentPraant WITH(NOLOCK) ON ParentPraant.GeoUnitID=GUM.ParentPraantID
	LEFT JOIN GeoUnitMaster ParentMahaanagar WITH(NOLOCK) ON ParentMahaanagar.GeoUnitID=GUM.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster ParentVibhaag WITH(NOLOCK) ON ParentVibhaag.GeoUnitID=GUM.ParentVibhaagID
	LEFT JOIN GeoUnitMaster ParentBhaag WITH(NOLOCK) ON ParentBhaag.GeoUnitID=GUM.ParentBhaagID
	LEFT JOIN GeoUnitMaster ParentNagar WITH(NOLOCK) ON ParentNagar.GeoUnitID=GUM.ParentNagarID
	LEFT JOIN GeoUnitMaster ParentShahar WITH(NOLOCK) ON ParentShahar.GeoUnitID=GUM.ParentShaharID
	LEFT JOIN GeoUnitMaster ParentMandal WITH(NOLOCK) ON ParentMandal.GeoUnitID=GUM.ParentMandalID
	LEFT JOIN GeoUnitMaster ParentGraam WITH(NOLOCK) ON ParentGraam.GeoUnitID=GUM.ParentGraamID
	LEFT JOIN GeoUnitMaster ParentVasti WITH(NOLOCK) ON ParentVasti.GeoUnitID=GUM.ParentVastiID
	LEFT JOIN GeoUnitMaster ParentAkhilBhaaratiya WITH(NOLOCK) ON ParentAkhilBhaaratiya.GeoUnitID=GUM.ParentAkhilBhaaratiyaID
	LEFT JOIN GeoUnitMaster ParentUpaNagar WITH(NOLOCK) ON ParentUpaNagar.GeoUnitID=GUM.ParentUpaNagarID
    
	WHERE GUM.PraantID=@iPraantID
		AND GUM.IsActive=1 
		AND ((@iMyDaayitvaLevelName='Kshetra' AND GUM.ParentKshetraID=@iMyDaayitvaGeoUnitID)	
			OR (@iMyDaayitvaLevelName='Praant' AND GUM.ParentPraantID=@iMyDaayitvaGeoUnitID)	
			OR (@iMyDaayitvaLevelName='Mahaanagar' AND GUM.ParentMahaanagarID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Vibhaag' AND GUM.ParentVibhaagID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Bhaag' AND GUM.ParentBhaagID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Shahar' AND GUM.ParentShaharID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Nagar' AND GUM.ParentNagarID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Mandal' AND GUM.ParentMandalID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Graam' AND GUM.ParentGraamID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Vasti' AND GUM.ParentVastiID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='AkhilBhaaratiya' AND GUM.ParentAkhilBhaaratiyaID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='UpaNagar' AND GUM.ParentUpaNagarID=@iMyDaayitvaGeoUnitID)
			OR GUM.GeoUnitID=@iMyDaayitvaGeoUnitID
		)
		AND SwayamsevakMaster.IsActive=1 
		AND (SwayamsevakOtherInfo.BloodGroupID=@iBloodGroupID OR @iBloodGroupID IS NULL)
		AND (SwayamsevakOtherInfo.MotherTongueID=@iMotherTongueID OR @iMotherTongueID IS NULL)
		AND (SwayamsevakOtherInfo.ShaakhaaExperienceYearID=@iShaakhaaExperienceYearID OR ISNULL(@iShaakhaaExperienceYearID,0)=0)
		AND (GUM.GeoUnitID=@iGeoUnitID OR GUM.ParentMandalID=@iGeoUnitID OR GUM.ParentNagarID=@iGeoUnitID OR GUM.ParentShaharID=@iGeoUnitID 
			OR GUM.ParentBhaagID=@iGeoUnitID OR GUM.ParentUpaNagarID=@iGeoUnitID OR @iGeoUnitID IS NULL)
		AND ((SwayamsevakOtherInfo.IsPratidnyit=1 AND @iIsPratidnyit=1) OR ISNULL(@iIsPratidnyit,0)=0)
		AND (SwayamsevakOtherInfo.PratidnyaYear=@iPratidnyaYear OR @iPratidnyaYear IS NULL)
		AND ((SwayamsevakOtherInfo.IsGanaveshComplete=@iIsGanaveshComplete AND @iIsGanaveshComplete=1) OR ISNULL(@iIsGanaveshComplete,0)=0)
		AND ((SwayamsevakOtherInfo.HasCap=0 AND @iNoCap=1) OR ISNULL(@iNoCap,0)=0)
		AND ((SwayamsevakOtherInfo.HasShirt=0 AND @iNoShirt=1) OR ISNULL(@iNoShirt,0)=0)
		AND ((SwayamsevakOtherInfo.HasPant=0 AND @iNoPant=1) OR ISNULL(@iNoPant,0)=0)
		AND ((SwayamsevakOtherInfo.HasBelt=0 AND @iNoBelt=1) OR ISNULL(@iNoBelt,0)=0)
		AND ((SwayamsevakOtherInfo.HasShoes=0 AND @iNoShoes=1) OR ISNULL(@iNoShoes,0)=0)
		AND ((SwayamsevakOtherInfo.HasSocks=0 AND @iNoSocks=1) OR ISNULL(@iNoSocks,0)=0)
		AND ((SwayamsevakOtherInfo.HasDanda=0 AND @iNoDanda=1) OR ISNULL(@iNoDanda,0)=0)
		AND ((@iVehicleType='2-Wheeler' AND SwayamsevakOtherInfo.Has2WVehicle=1)
			OR (@iVehicleType='3-Wheeler' AND SwayamsevakOtherInfo.Has3WVehicle=1)
			OR (@iVehicleType='4-Wheeler' AND SwayamsevakOtherInfo.Has4WVehicle=1)
			OR @iVehicleType IS NULL)
		AND ((SwayamsevakOtherInfo.HasVehicleDriver=1 AND @iHasDriver=1) OR ISNULL(@iHasDriver,0)=0)
		AND ((@iSanghaShikshanCode='Praathamik' AND (SwayamsevakSanghaShikshan.PraathamikYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode='Pratham' AND (SwayamsevakSanghaShikshan.PrathamVarshaYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode='Dwitiya' AND (SwayamsevakSanghaShikshan.DwitiyaVarshaYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR (@iSanghaShikshanCode='Trutiya' AND (SwayamsevakSanghaShikshan.TrutiyaVarshaYear BETWEEN @iSanghaShikshanYearFrom AND @iSanghaShikshanYearTo))
			OR @iSanghaShikshanCode IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakShaaririkVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@iPraantID AND StaticMaster.StaticID=SwayamsevakShaaririkVishay.ShaaririkVishayID
			WHERE SwayamsevakShaaririkVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakShaaririkVishay.VishayFamiliarity=1
			AND @iMukhyaShaaririkVishayCodes LIKE CONCAT('%',StaticMaster.Code,'%')) 
			OR @iMukhyaShaaririkVishayCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakShaaririkVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@iPraantID AND StaticMaster.StaticID=SwayamsevakShaaririkVishay.ShaaririkVishayID
			WHERE SwayamsevakShaaririkVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakShaaririkVishay.VishayFamiliarity=9
			AND @iAnyaShaaririkVishayCodes LIKE CONCAT('%',StaticMaster.Code,'%')) 
			OR @iAnyaShaaririkVishayCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@iPraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=1
			AND @iPrathamVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%')) 
			OR @iPrathamVaadyaCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@iPraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=2
			AND @iDwitiyaVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%')) 
			OR @iDwitiyaVaadyaCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@iPraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=3
			AND @iTrutiyaVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%')) 
			OR @iTrutiyaVaadyaCodes IS NULL)
		AND (EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
			INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.PraantID=@iPraantID AND StaticMaster.StaticID=SwayamsevakGhoshVishay.VaadyaID
			WHERE SwayamsevakGhoshVishay.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakGhoshVishay.VaadyaFamiliarity=9
			AND @iAnyaVaadyaCodes LIKE CONCAT('%',StaticMaster.Code,'%')) 
			OR @iAnyaVaadyaCodes IS NULL)
		AND (SwayamsevakOccupation.OccupationCategoryID=@iOccupationCategoryID OR @iOccupationCategoryID IS NULL)

		AND (SwayamsevakOccupation.EducationUniversityID=@iEducationUniversityID OR @iEducationUniversityID IS NULL)
		AND (SwayamsevakOccupation.EducationUniversityName LIKE CONCAT('%',@iEducationUniversityName,'%') OR ISNULL(@iEducationUniversityName,'')='')
		AND (SwayamsevakOccupation.EducationInstitutionID=@iEducationInstitutionID OR @iEducationInstitutionID IS NULL)
		AND (SwayamsevakOccupation.EducationInstitutionName LIKE CONCAT('%',@iEducationInstitutionName,'%') OR ISNULL(@iEducationInstitutionName,'')='')
		AND (SwayamsevakOccupation.EducationProgramID=@iEducationProgramID OR @iEducationProgramID IS NULL)
		AND (SwayamsevakOccupation.EducationProgramName LIKE CONCAT('%',@iEducationProgramName,'%') OR ISNULL(@iEducationProgramName,'')='')
		AND (SwayamsevakOccupation.EducationCourseID=@iEducationCourseID OR @iEducationCourseID IS NULL)
		AND (SwayamsevakOccupation.EducationCourseName LIKE CONCAT('%',@iEducationCourseName,'%') OR ISNULL(@iEducationCourseName,'')='')
		AND (SwayamsevakOccupation.EducationStandardID=@iEducationStandardID OR @iEducationStandardID IS NULL)
		AND (SwayamsevakOccupation.EducationStandardName LIKE CONCAT('%',@iEducationStandardName,'%') OR ISNULL(@iEducationStandardName,'')='')

		AND (SwayamsevakOccupation.GovernmentDepartment LIKE CONCAT('%',@iGovernmentDepartment,'%') OR @iGovernmentDepartment IS NULL)
		AND (SwayamsevakOccupation.Designation LIKE CONCAT('%',@iDesignation,'%') OR @iDesignation IS NULL)
		AND (SwayamsevakOccupation.OfficeLocation LIKE CONCAT('%',@iOfficeLocation,'%') OR @iOfficeLocation IS NULL)
		AND (@iWeeklyOffDayIDs LIKE CONCAT('%',SwayamsevakOccupation.WeeklyOffDayIDs,'%') OR @iWeeklyOffDayIDs IS NULL)
		AND (SwayamsevakOccupation.OrganizationName LIKE CONCAT('%',@iOrganizationName,'%') OR @iOrganizationName IS NULL)
		AND (SwayamsevakOccupation.IndustryVertical LIKE CONCAT('%',@iIndustryVertical,'%') OR @iIndustryVertical IS NULL)
		AND (SwayamsevakOccupation.OrganizationAtRetirement LIKE CONCAT('%',@iOrganizationAtRetirement,'%') OR @iOrganizationAtRetirement IS NULL)
		AND (SwayamsevakOccupation.DesignationAtRetirement LIKE CONCAT('%',@iDesignationAtRetirement,'%') OR @iDesignationAtRetirement IS NULL)
		AND (SwayamsevakOccupation.DepartmentAtRetirement LIKE CONCAT('%',@iDepartmentAtRetirement,'%') OR @iDepartmentAtRetirement IS NULL)
		AND (DaayitvaMaster.DaayitvaForID=@iDaayitvaForID OR @iDaayitvaForID IS NULL)
		AND (DaayitvaMaster.DaayitvaID=@iDaayitvaID OR @iDaayitvaID IS NULL)
		AND (SwayamsevakDaayitva.LevelID=@iDaayitvaLevelID OR @iDaayitvaLevelID IS NULL)
		AND (SwayamsevakDaayitva.DaayitvaGeoUnitID=@iDaayitvaGeoUnitID OR @iDaayitvaGeoUnitID IS NULL)

		AND (SwayamsevakMaster.FullName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR SwayamsevakMaster.MobileNumber LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentKshetra.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentPraant.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentMahaanagar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentVibhaag.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentBhaag.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentNagar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentUpaNagar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentShahar.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentMandal.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentGraam.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ParentVasti.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR GUM.GeoUnitName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR DaayitvaMaster.DaayitvaName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ISNULL(@iSearchCriteria,'')='' )
	ORDER BY CASE WHEN @iSortOrder='FullName' THEN SwayamsevakMaster.FullName 
		WHEN @iSortOrder='SwayamsevakID' THEN RIGHT('000000' + CONVERT(NVARCHAR(8),SwayamsevakMaster.SwayamsevakID,2), 8) END
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Basic Info
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakBasicInfoForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	SELECT DISTINCT SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakMaster.LinkedGeoUnitID
		,LinkedGeo.GeoUnitName AS LinkedGeoUnitName
		,SwayamsevakMaster.LinkedShaakhaaID
		,LinkedShaakhaa.GeoUnitName AS LinkedShaakhaaName
		,SwayamsevakMaster.PreferredLanguageID
		,PrefLanguage.Code AS PreferredLanguageCode
		,SwayamsevakMaster.CanUseApp
	FROM SwayamsevakMaster WITH(NOLOCK) 
	LEFT JOIN GeoUnitMaster LinkedGeo WITH(NOLOCK) ON LinkedGeo.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN GeoUnitMaster LinkedShaakhaa WITH(NOLOCK) ON LinkedShaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
	WHERE SwayamsevakMaster.SwayamsevakID=@iSwayamsevakID;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Other Info
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakOtherInfoForApp]
	@iAppUserID INT=81
	,@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT 
		/* Other Info */
		SwayamsevakOtherInfo.SwayamsevakOtherInfoID
		,SwayamsevakOtherInfo.SwayamsevakID
		,SwayamsevakOtherInfo.PraantID
		,SwayamsevakOtherInfo.BloodGroupID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN BloodGroup.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN BloodGroup.CodeForDisplayHindi
			ELSE BloodGroup.CodeForDisplay END) AS BloodGroupCode
		,SwayamsevakOtherInfo.MotherTongueID
		,SwayamsevakOtherInfo.MotherTongueCode
		,SwayamsevakOtherInfo.BirthDate
		,SwayamsevakOtherInfo.SanghaPraveshYear
		,SwayamsevakOtherInfo.FacebookUsage
		,SwayamsevakOtherInfo.TwitterUsage
		,SwayamsevakOtherInfo.KooUsage
		,SwayamsevakOtherInfo.InstagramUsage
		,SwayamsevakOtherInfo.IsPratidnyit
		,SwayamsevakOtherInfo.PratidnyaYear
		,SwayamsevakOtherInfo.IsGanaveshComplete
		,SwayamsevakOtherInfo.HasCap
		,SwayamsevakOtherInfo.HasShirt
		,SwayamsevakOtherInfo.HasPant
		,SwayamsevakOtherInfo.HasBelt
		,SwayamsevakOtherInfo.HasShoes
		,SwayamsevakOtherInfo.HasSocks
		,SwayamsevakOtherInfo.HasDanda

		,SwayamsevakOtherInfo.HasShaakhaaSanchaalanExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.ShaakhaaExperienceYearID
		,Experience.CodeForDisplay AS ShaakhaaExperienceYearCode
		,SwayamsevakOtherInfo.HasShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience

		,SwayamsevakOtherInfo.Has2WVehicle
		,SwayamsevakOtherInfo.Has3WVehicle
		,SwayamsevakOtherInfo.Has4WVehicle
		,SwayamsevakOtherInfo.HasVehicleDriver
		,SwayamsevakOtherInfo.AreaOfInterestIDs
		,SwayamsevakOtherInfo.AreaOfExpertiseIDs
		,SwayamsevakOtherInfo.SecondaryMobileNumber
		,SwayamsevakOtherInfo.OfficePhoneNumber
		,SwayamsevakOtherInfo.HomePhoneNumber
		,SwayamsevakOtherInfo.WhatsAppNumber
		,SwayamsevakOtherInfo.SecondaryEmail
		,SwayamsevakOtherInfo.FacebookPage
		,SwayamsevakOtherInfo.TwitterHandle
		,SwayamsevakOtherInfo.InstagramHandle
		,SwayamsevakOtherInfo.KooHandle

		,SwayamsevakOtherInfo.MaxDaayitva
		,SwayamsevakOtherInfo.HasBeenVistaarak
		,SwayamsevakOtherInfo.HasBeenPrachaarak
		,SwayamsevakOtherInfo.VistaarakWeekCount
		,SwayamsevakOtherInfo.VistaarakMonthCount
		,SwayamsevakOtherInfo.VistaarakYearCount
		,SwayamsevakOtherInfo.PrachaarakYearCount

		/* Address Master */
		,AddressMaster.AddressID
		,AddressMaster.CurrentAddressLine1
		,AddressMaster.CurrentAddressLine2
		,AddressMaster.CurrentGraamName
		,AddressMaster.CurrentPostOffice
		,AddressMaster.CurrentDistrictID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN CurrentDistrict.DistrictNameMarathi
			WHEN @iPrefLangID=@iHindi THEN CurrentDistrict.DistrictNameHindi
			ELSE CurrentDistrict.DistrictName END) AS CurrentDistrictName
		,AddressMaster.CurrentPinCode
		,AddressMaster.CurrentStateID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN CurrentState.StateNameMarathi
			WHEN @iPrefLangID=@iHindi THEN CurrentState.StateNameHindi
			ELSE CurrentState.StateName END) AS CurrentStateName
		,AddressMaster.PermanentAddressLine1
		,AddressMaster.PermanentAddressLine2
		,AddressMaster.PermanentGraamName
		,AddressMaster.PermanentPostOffice
		,AddressMaster.PermanentDistrictID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN PermanentDistrict.DistrictNameMarathi
			WHEN @iPrefLangID=@iHindi THEN PermanentDistrict.DistrictNameHindi
			ELSE PermanentDistrict.DistrictName END) AS PermanentDistrictName
		,AddressMaster.PermanentPinCode
		,AddressMaster.PermanentStateID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN PermanentState.StateNameMarathi
			WHEN @iPrefLangID=@iHindi THEN PermanentState.StateNameHindi
			ELSE PermanentState.StateName END) AS PermanentStateName
	FROM SwayamsevakOtherInfo WITH(NOLOCK) 
	LEFT JOIN StaticMaster BloodGroup WITH(NOLOCK) ON BloodGroup.StaticID=SwayamsevakOtherInfo.BloodGroupID
	LEFT JOIN StaticMaster Experience WITH(NOLOCK) ON Experience.StaticID=SwayamsevakOtherInfo.ShaakhaaExperienceYearID
	LEFT JOIN AddressMaster WITH(NOLOCK) ON AddressMaster.SwayamsevakID=SwayamsevakOtherInfo.SwayamsevakID
	LEFT JOIN StateMaster CurrentState WITH(NOLOCK) ON CurrentState.StateID=AddressMaster.CurrentStateID
	LEFT JOIN StateMaster PermanentState WITH(NOLOCK) ON PermanentState.StateID=AddressMaster.PermanentStateID
	LEFT JOIN DistrictMaster CurrentDistrict WITH(NOLOCK) ON CurrentDistrict.DistrictID=AddressMaster.CurrentDistrictID
	LEFT JOIN DistrictMaster PermanentDistrict WITH(NOLOCK) ON PermanentDistrict.DistrictID=AddressMaster.PermanentDistrictID
	WHERE SwayamsevakOtherInfo.SwayamsevakID=@iSwayamsevakID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Shangha Shikshan Shaaririk Vishay
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakSanghaShikshanShaaririkVishayForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT SwayamsevakSanghaShikshan.SwayamsevakSanghaShikshanID
		,SwayamsevakSanghaShikshan.SwayamsevakID
		,SwayamsevakSanghaShikshan.PraantID
		,SwayamsevakSanghaShikshan.PraathamikYear
		,SwayamsevakSanghaShikshan.PrathamVarshaYear
		,SwayamsevakSanghaShikshan.DwitiyaVarshaYear
		,SwayamsevakSanghaShikshan.TrutiyaVarshaYear
		,SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak
		,SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak
	FROM SwayamsevakSanghaShikshan WITH(NOLOCK) 
	WHERE SwayamsevakSanghaShikshan.SwayamsevakID=@iSwayamsevakID;

	/* Shaaririk */
	SELECT DISTINCT SwayamsevakShaaririkVishay.SwayamsevakShaaririkVishayID
		,SwayamsevakShaaririkVishay.PraantID
		,SwayamsevakShaaririkVishay.SwayamsevakID
	        ,SwayamsevakShaaririkVishay.ShaaririkVishayID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN ShaaririkVishay.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN ShaaririkVishay.CodeForDisplayHindi
			ELSE ShaaririkVishay.CodeForDisplay END) AS ShaaririkVishayCode
		,SwayamsevakShaaririkVishay.VishayFamiliarity
	FROM SwayamsevakShaaririkVishay WITH(NOLOCK) 
	LEFT JOIN StaticMaster ShaaririkVishay WITH(NOLOCK) ON ShaaririkVishay.StaticID=SwayamsevakShaaririkVishay.ShaaririkVishayID
	WHERE SwayamsevakShaaririkVishay.SwayamsevakID=@iSwayamsevakID;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Shangha Shikshan
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakSanghaShikshanForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	SELECT DISTINCT SwayamsevakSanghaShikshan.SwayamsevakSanghaShikshanID
		,SwayamsevakSanghaShikshan.SwayamsevakID
		,SwayamsevakSanghaShikshan.PraantID
		,SwayamsevakSanghaShikshan.PraathamikYear
		,SwayamsevakSanghaShikshan.PrathamVarshaYear
		,SwayamsevakSanghaShikshan.DwitiyaVarshaYear
		,SwayamsevakSanghaShikshan.TrutiyaVarshaYear
		,SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak
		,SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak
	FROM SwayamsevakSanghaShikshan WITH(NOLOCK)
	WHERE SwayamsevakSanghaShikshan.SwayamsevakID=@iSwayamsevakID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Occupation
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakOccupationForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT SwayamsevakOccupation.SwayamsevakOccupationID
		,SwayamsevakOccupation.SwayamsevakID
		,SwayamsevakOccupation.PraantID
	        ,SwayamsevakOccupation.OccupationCategoryID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN Occupation.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN Occupation.CodeForDisplayHindi
			ELSE Occupation.CodeForDisplay END) AS OccupationCategoryCode

		,SwayamsevakOccupation.EducationUniversityID
		,SwayamsevakOccupation.EducationUniversityName
		,SwayamsevakOccupation.EducationInstitutionID
		,SwayamsevakOccupation.EducationStandardName
		,SwayamsevakOccupation.EducationCourseID
		,SwayamsevakOccupation.EducationCourseName

		,SwayamsevakOccupation.EducationInstitutionName
		,SwayamsevakOccupation.EducationStandardID
		,SwayamsevakOccupation.EducationProgramID
		,SwayamsevakOccupation.EducationProgramName
		,SwayamsevakOccupation.EducationExpectedCompletionYear
		,SwayamsevakOccupation.SchoolJuniorCollegeName
		,SwayamsevakOccupation.JuniorCollegeProgramName
		,SwayamsevakOccupation.GovernmentDepartment
		,SwayamsevakOccupation.Designation
		,SwayamsevakOccupation.OfficeLocation
		,SwayamsevakOccupation.WeeklyOffDayIDs
		,SwayamsevakOccupation.WeeklyOffCycleID
		,SwayamsevakOccupation.IsShiftDuty
		,SwayamsevakOccupation.OfficeTimingFrom
		,SwayamsevakOccupation.OfficeTimingTo
		,SwayamsevakOccupation.OrganizationName
		,SwayamsevakOccupation.IndustryVertical
		,SwayamsevakOccupation.OrganizationAtRetirement
		,SwayamsevakOccupation.DesignationAtRetirement
		,SwayamsevakOccupation.DepartmentAtRetirement

		,SwayamsevakOccupation.Education
	FROM SwayamsevakOccupation WITH(NOLOCK) 
	LEFT JOIN StaticMaster Occupation WITH(NOLOCK) ON Occupation.StaticID=SwayamsevakOccupation.OccupationCategoryID
	WHERE SwayamsevakOccupation.SwayamsevakID=@iSwayamsevakID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Shaaririk Ghosh 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakShaaririkGhoshForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT SwayamsevakShaaririkVishay.SwayamsevakShaaririkVishayID
		,SwayamsevakShaaririkVishay.PraantID
		,SwayamsevakShaaririkVishay.SwayamsevakID
	        ,SwayamsevakShaaririkVishay.ShaaririkVishayID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN ShaaririkVishay.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN ShaaririkVishay.CodeForDisplayHindi
			ELSE ShaaririkVishay.CodeForDisplay END) AS ShaaririkVishayCode
		,SwayamsevakShaaririkVishay.VishayFamiliarity
	FROM SwayamsevakShaaririkVishay WITH(NOLOCK) 
	LEFT JOIN StaticMaster ShaaririkVishay WITH(NOLOCK) ON ShaaririkVishay.StaticID=SwayamsevakShaaririkVishay.ShaaririkVishayID
	WHERE SwayamsevakShaaririkVishay.SwayamsevakID=@iSwayamsevakID;

	/* Ghosh */
	SELECT DISTINCT SwayamsevakGhoshVishay.SwayamsevakGhoshVishayID
		,SwayamsevakGhoshVishay.PraantID
		,SwayamsevakGhoshVishay.SwayamsevakID
	        ,SwayamsevakGhoshVishay.VaadyaID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN Vaadya.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN Vaadya.CodeForDisplayHindi
			ELSE Vaadya.CodeForDisplay END) AS VaadyaCode
		,SwayamsevakGhoshVishay.VaadyaFamiliarity
		,SwayamsevakGhoshVishay.RachanaaCount
		,SwayamsevakGhoshVishay.IsUnderstandLipi
	FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
	LEFT JOIN StaticMaster Vaadya WITH(NOLOCK) ON Vaadya.StaticID=SwayamsevakGhoshVishay.VaadyaID
	WHERE SwayamsevakGhoshVishay.SwayamsevakID=@iSwayamsevakID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Ghosh 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakGhoshForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	/* Ghosh */
	SELECT DISTINCT SwayamsevakGhoshVishay.SwayamsevakGhoshVishayID
		,SwayamsevakGhoshVishay.PraantID
		,SwayamsevakGhoshVishay.SwayamsevakID
	        ,SwayamsevakGhoshVishay.VaadyaID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN Vaadya.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN Vaadya.CodeForDisplayHindi
			ELSE Vaadya.CodeForDisplay END) AS VaadyaCode
		,SwayamsevakGhoshVishay.VaadyaFamiliarity
		,SwayamsevakGhoshVishay.RachanaaCount
		,SwayamsevakGhoshVishay.IsUnderstandLipi
	FROM SwayamsevakGhoshVishay WITH(NOLOCK) 
	LEFT JOIN StaticMaster Vaadya WITH(NOLOCK) ON Vaadya.StaticID=SwayamsevakGhoshVishay.VaadyaID
	WHERE SwayamsevakGhoshVishay.SwayamsevakID=@iSwayamsevakID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Daayitva 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakDaayitvaForApp]
	@iAppUserID INT=81
	,@iSwayamsevakID INT=NULL
	,@iSwayamsevakDaayitvaID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	SELECT @iPraantID=PraantID, @iPrefLangID=PreferredLanguageID 
	FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID;
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT SwayamsevakDaayitva.SwayamsevakDaayitvaID
		,SwayamsevakDaayitva.PraantID
		,SwayamsevakDaayitva.SwayamsevakID
	        ,SwayamsevakDaayitva.DaayitvaID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN DaayitvaMaster.DaayitvaNameMarathi
			WHEN @iPrefLangID=@iHindi THEN DaayitvaMaster.DaayitvaNameHindi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,SwayamsevakDaayitva.LevelID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN LevelMaster.LevelMarathi
			WHEN @iPrefLangID=@iHindi THEN LevelMaster.LevelHindi
			ELSE LevelMaster.LevelEnglish END) AS LevelName
		,SwayamsevakDaayitva.DaayitvaGeoUnitID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN GeoUnitMaster.GeoUnitNameMarathi
			WHEN @iPrefLangID=@iHindi THEN GeoUnitMaster.GeoUnitNameHindi
			ELSE GeoUnitMaster.GeoUnitName END) AS DaayitvaGeoUnitName
		,SwayamsevakDaayitva.GatividhiID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN GatividhiMaster.GatividhiNameMarathi
			WHEN @iPrefLangID=@iHindi THEN GatividhiMaster.GatividhiNameHindi
			ELSE GatividhiMaster.GatividhiNameEnglish END) GatividhiName
		,SwayamsevakDaayitva.AayaamID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN AayaamMaster.AayaamNameMarathi
			WHEN @iPrefLangID=@iHindi THEN AayaamMaster.AayaamNameHindi
			ELSE AayaamMaster.AayaamNameEnglish END) AS AayaamName
		,SwayamsevakDaayitva.StartYear
		,SwayamsevakDaayitva.EndYear
		,SwayamsevakDaayitva.IsCurrent
	FROM SwayamsevakDaayitva WITH(NOLOCK) 
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID
	WHERE (SwayamsevakDaayitva.SwayamsevakID=@iSwayamsevakID OR @iSwayamsevakID IS NULL)
	AND (SwayamsevakDaayitva.SwayamsevakDaayitvaID=@iSwayamsevakDaayitvaID OR @iSwayamsevakDaayitvaID IS NULL)
	AND SwayamsevakDaayitva.IsActive=1;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Other Daayitva 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakOtherDaayitvaForApp]
	@iAppUserID INT
	,@iSwayamsevakID INT=NULL
	,@iSwayamsevakOtherDaayitvaID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @PraantID INT, @PrefLangID INT, @Marathi INT, @Hindi INT;
	SET @PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	
		SELECT DISTINCT SwayamsevakOtherDaayitva.SwayamsevakOtherDaayitvaID
		,SwayamsevakOtherDaayitva.PraantID
		,SwayamsevakOtherDaayitva.SwayamsevakID
	        ,SwayamsevakOtherDaayitva.SanghaPreritSansthaaID
		--,SanghaPreritSansthaa.SansthaaName AS SanghaPreritSansthaaName
		,(CASE WHEN @PrefLangID=@Hindi THEN SanghaPreritSansthaa.SansthaaNameHindi
				WHEN @PrefLangID=@Marathi THEN SanghaPreritSansthaa.SansthaaNameMarathi
				ELSE SanghaPreritSansthaa.SansthaaName END) AS SanghaPreritSansthaaName

		,SwayamsevakOtherDaayitva.SocialOrganizationName
		,SwayamsevakOtherDaayitva.Designation
		,SwayamsevakOtherDaayitva.Remark
		,SwayamsevakOtherDaayitva.StartYear
		,SwayamsevakOtherDaayitva.EndYear
		,SwayamsevakOtherDaayitva.AreaOfOperationIDs
		,SwayamsevakOtherDaayitva.MainAreaOfOperationID
		,SwayamsevakOtherDaayitva.IsCurrent

	FROM SwayamsevakOtherDaayitva WITH(NOLOCK) 
	LEFT JOIN SanghaPreritSansthaa WITH(NOLOCK) ON SanghaPreritSansthaa.SanghaPreritSansthaaID=SwayamsevakOtherDaayitva.SanghaPreritSansthaaID
	WHERE (SwayamsevakOtherDaayitva.SwayamsevakID=@iSwayamsevakID OR @iSwayamsevakID IS NULL)
	AND (SwayamsevakOtherDaayitva.SwayamsevakOtherDaayitvaID=@iSwayamsevakOtherDaayitvaID OR @iSwayamsevakOtherDaayitvaID IS NULL)
	AND SwayamsevakOtherDaayitva.IsActive=1;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Other Daayitva 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakDaayitvaPageData]
	@iAppUserID INT
	,@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT;
	DECLARE @iDaayitvaForPreritID INT, @iDaayitvaForSocialID INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @iDaayitvaForPreritID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' AND Code='SanghaPreritSansthaa');
	SET @iDaayitvaForSocialID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' AND Code='OtherSocialOrganization');
	
	SELECT SwayamsevakOtherInfo.SwayamsevakID
		,SwayamsevakOtherInfo.MaxDaayitva AS MaxPastDaayitva
		,SwayamsevakOtherInfo.MaxPastDaayitvaFromYear
		,SwayamsevakOtherInfo.MaxPastDaayitvaToYear
		,SwayamsevakOtherInfo.HasBeenVistaarak
		,SwayamsevakOtherInfo.VistaarakWeekCount
		,SwayamsevakOtherInfo.VistaarakMonthCount
		,SwayamsevakOtherInfo.VistaarakYearCount
		,SwayamsevakOtherInfo.HasBeenPrachaarak
		,SwayamsevakOtherInfo.PrachaarakYearCount
		,SwayamsevakOtherInfo.MaxDaayitvaWhenPrachaarak
	FROM SwayamsevakOtherInfo WITH(NOLOCK) 
	WHERE SwayamsevakOtherInfo.SwayamsevakID=@iSwayamsevakID
	AND SwayamsevakOtherInfo.IsActive=1;

	SELECT DISTINCT DaayitvaMaster.DaayitvaForID
		,StaticMaster.Code AS DaayitvaForCode
		,SwayamsevakDaayitva.SwayamsevakDaayitvaID AS DaayitvaDataID
		,CONCAT(GeoUnitMaster.GeoUnitName,', ',
			LevelMaster.LevelName,', ',
			ISNULL((CASE WHEN @iPrefLangID=@iHindi THEN GatividhiMaster.GatividhiNameHindi
				WHEN @iPrefLangID=@iMarathi THEN GatividhiMaster.GatividhiNameMarathi
				ELSE GatividhiMaster.GatividhiName END),''),
			ISNULL((CASE WHEN @iPrefLangID=@iHindi THEN AayaamMaster.AayaamNameHindi
				WHEN @iPrefLangID=@iMarathi THEN AayaamMaster.AayaamNameMarathi
				ELSE AayaamMaster.AayaamName END),''),', ',
			ISNULL((CASE WHEN @iPrefLangID=@iHindi THEN DaayitvaMaster.DaayitvaNameHindi
				WHEN @iPrefLangID=@iMarathi THEN DaayitvaMaster.DaayitvaNameMarathi
				ELSE DaayitvaMaster.DaayitvaNameEnglish END),''),', ',
			(CASE WHEN SwayamsevakDaayitva.StartYear IS NOT NULL 
				THEN CONCAT(', ',SwayamsevakDaayitva.StartYear) ELSE '' END),
			(CASE WHEN SwayamsevakDaayitva.EndYear IS NOT NULL 
				THEN CONCAT(' - ',SwayamsevakDaayitva.EndYear) ELSE '' END)) AS StringValue
	FROM SwayamsevakDaayitva WITH(NOLOCK) 
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=DaayitvaMaster.DaayitvaForID 
		AND StaticMaster.PraantID=@iPraantID AND StaticMaster.EntityType='DaayitvaFor'
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID
	WHERE SwayamsevakDaayitva.SwayamsevakID=@iSwayamsevakID
	AND SwayamsevakDaayitva.IsActive=1

	UNION ALL
	SELECT DISTINCT (CASE WHEN SwayamsevakOtherDaayitva.SanghaPreritSansthaaID IS NOT NULL 
		THEN @iDaayitvaForPreritID ELSE @iDaayitvaForSocialID END) AS DaayitvaForID
		,(CASE WHEN SwayamsevakOtherDaayitva.SanghaPreritSansthaaID IS NOT NULL 
		THEN 'SanghaPreritSansthaa' ELSE 'OtherSocialOrganization' END) AS DaayitvaForCode
		,SwayamsevakOtherDaayitva.SwayamsevakOtherDaayitvaID AS DaayitvaDataID
		,CONCAT(ISNULL(
			(CASE WHEN @iPrefLangID=@iHindi THEN SanghaPreritSansthaa.SansthaaNameHindi
				WHEN @iPrefLangID=@iMarathi THEN SanghaPreritSansthaa.SansthaaNameMarathi
				ELSE SanghaPreritSansthaa.SansthaaName END)
				,SwayamsevakOtherDaayitva.SocialOrganizationName),
			', ',
			SwayamsevakOtherDaayitva.Designation,', ',
			(CASE WHEN SwayamsevakOtherDaayitva.StartYear IS NOT NULL 
				THEN CONCAT(', ',SwayamsevakOtherDaayitva.StartYear) ELSE '' END),
			(CASE WHEN SwayamsevakOtherDaayitva.EndYear IS NOT NULL 
				THEN CONCAT(' - ',SwayamsevakOtherDaayitva.EndYear) ELSE '' END)) AS StringValue
	FROM SwayamsevakOtherDaayitva WITH(NOLOCK) 
	LEFT JOIN SanghaPreritSansthaa WITH(NOLOCK) ON SanghaPreritSansthaa.SanghaPreritSansthaaID=SwayamsevakOtherDaayitva.SanghaPreritSansthaaID
	WHERE SwayamsevakOtherDaayitva.SwayamsevakID=@iSwayamsevakID
	AND SwayamsevakOtherDaayitva.IsActive=1;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Swayamsevak Other Daayitva 
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakSoochisForApp]
	@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	SELECT DISTINCT SoochiMember.SwayamsevakID
		,SoochiMember.SoochiID
		,SoochiMaster.SoochiName
	FROM SoochiMember WITH(NOLOCK)
	LEFT JOIN SoochiMaster WITH(NOLOCK) ON SoochiMaster.SoochiID=SoochiMember.SoochiID
	WHERE SoochiMember.SwayamsevakID=@iSwayamsevakID;

	/* Soochi Sharing */
	SELECT DISTINCT SoochiSharing.SwayamsevakID
		,SoochiSharing.SoochiID
		,SoochiMaster.SoochiName
		,ISNULL(SoochiSharing.CanEdit,0) AS CanEdit
	FROM SoochiSharing WITH(NOLOCK)
	LEFT JOIN SoochiMaster WITH(NOLOCK) ON SoochiMaster.SoochiID=SoochiSharing.SoochiID
	WHERE SoochiSharing.SwayamsevakID=@iSwayamsevakID;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 18-07-2021
-- Description:	Getting Join RSS for Grid
-- ======================================================
ALTER PROCEDURE [dbo].[spGetJoinRSSGridByStatus]
	@iAppUserID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iGenderIDMale INT, @iGenderIDFemale INT, @iMyDaayitvaGeoUnitID INT, @iMyDaayitvaLevelName NVARCHAR(20);
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iGenderIDMale=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='Gender' AND Code='Male');
	SET @iGenderIDFemale=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='Gender' AND Code='Female');

	SELECT @iMyDaayitvaLevelName=LevelName, @iMyDaayitvaGeoUnitID=DaayitvaGeoUnitID 
	FROM SwayamsevakDaayitva WITH(NOLOCK) 
	INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1;

	SELECT JoinRSSMaster.StatusID
		,JRStatus.Code AS StatusCode
		--,JoinRSSMaster.GenderID
		,JRStatus.DisplaySequence
		,SUM(CASE WHEN JoinRSSMaster.GenderID=@iGenderIDFemale THEN 1 ELSE 0 END) AS FemaleCount
		,SUM(CASE WHEN JoinRSSMaster.GenderID=@iGenderIDMale THEN 1 ELSE 0 END) AS MaleCount
	FROM JoinRSSMaster WITH(NOLOCK) 
	LEFT JOIN StaticMaster Gender WITH(NOLOCK) ON Gender.PraantID=@iPraantID AND Gender.StaticID=JoinRSSMaster.GenderID
	LEFT JOIN StaticMaster JRStatus WITH(NOLOCK) ON JRStatus.PraantID=@iPraantID AND JRStatus.StaticID=JoinRSSMaster.StatusID

	LEFT JOIN GeoUnitMaster JRBhaag WITH(NOLOCK) ON JRBhaag.GeoUnitID=JoinRSSMaster.BhaagID
	WHERE ((@iMyDaayitvaLevelName='Kshetra' AND JRBhaag.ParentKshetraID=@iMyDaayitvaGeoUnitID)
		OR (@iMyDaayitvaLevelName='Praant' AND JRBhaag.ParentPraantID=@iMyDaayitvaGeoUnitID)
		OR (@iMyDaayitvaLevelName='Mahaanagar' AND JRBhaag.ParentMahaanagarID=@iMyDaayitvaGeoUnitID)
		OR (@iMyDaayitvaLevelName='Vibhaag' AND JRBhaag.ParentVibhaagID=@iMyDaayitvaGeoUnitID)
		OR (@iMyDaayitvaLevelName='Bhaag' AND JRBhaag.GeoUnitID=@iMyDaayitvaGeoUnitID)
		OR (@iMyDaayitvaLevelName='Shahar' AND JoinRSSMaster.ShaharID=@iMyDaayitvaGeoUnitID)
		OR (@iMyDaayitvaLevelName='Nagar' AND JoinRSSMaster.NagarID=@iMyDaayitvaGeoUnitID)
		)
	GROUP BY JoinRSSMaster.StatusID,JRStatus.Code,JRStatus.DisplaySequence
	ORDER BY JRStatus.DisplaySequence

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Join RSS for Grid
-- ======================================================
ALTER PROCEDURE [dbo].[spGetJoinRSSGridForApp]
	@iAppUserID INT=NULL
	,@iSearchCriteria NVARCHAR(50)=NULL
	,@iGeoUnitID INT=NULL
	,@iStatusID INT=NULL
	,@iJoiningDateFrom NVARCHAR(10)=NULL
	,@iJoiningDateTo NVARCHAR(10)=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @PraantID INT, @PrefLangID INT, @Marathi INT, @Hindi INT,@MyDaayitvaGeoUnitID INT;
	DECLARE @MyDaayitvaLevelName NVARCHAR(20), @GenderIDMale INT, @GenderIDFemale INT;
	DECLARE @JDFrom DATE, @JDTo DATE;
	SET @PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @GenderIDMale=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='Gender' AND Code='Male');
	SET @GenderIDFemale=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID AND EntityType='Gender' AND Code='Female');

	IF @iJoiningDateFrom IS NULL 
	BEGIN
		SET @JDFrom = NULL;
	END
	ELSE
	BEGIN
		SET @JDFrom=CONVERT(DATE,CONCAT(SUBSTRING(@iJoiningDateFrom,7,4), '-', SUBSTRING(@iJoiningDateFrom,4,2), '-', SUBSTRING(@iJoiningDateFrom,1,2)));
	END

	IF ISNULL(@iGeoUnitID,0)=0 
	BEGIN
		SET @MyDaayitvaLevelName=(SELECT LevelName FROM SwayamsevakDaayitva WITH(NOLOCK) 
			INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
			WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1);
		SET @MyDaayitvaGeoUnitID=(SELECT DaayitvaGeoUnitID FROM SwayamsevakDaayitva WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
			AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1);
	END
	ELSE
	BEGIN
		SET @MyDaayitvaLevelName=(SELECT LevelName FROM GeoUnitMaster WITH(NOLOCK) 
			INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=GeoUnitMaster.LevelID
			WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
		SET @MyDaayitvaGeoUnitID=@iGeoUnitID;
	END

	IF @iJoiningDateTo IS NULL 
	BEGIN
		SET @JDTo = NULL;
	END
	ELSE
	BEGIN
		SET @JDTo=CONVERT(DATE,CONCAT(SUBSTRING(@iJoiningDateTo,7,4), '-', SUBSTRING(@iJoiningDateTo,4,2), '-', SUBSTRING(@iJoiningDateTo,1,2)));
	END

	SELECT DISTINCT JoinRSSMaster.JoinRSSID
		,JoinRSSMaster.PraantID
		,JoinRSSMaster.Name
		,JoinRSSMaster.MobileNumber
	        ,JoinRSSMaster.Email
		,JoinRSSMaster.GenderID
		,(CASE WHEN @PrefLangID=@Marathi THEN Gender.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN Gender.CodeForDisplayHindi
			ELSE Gender.CodeForDisplay END) AS GenderCode
		,JoinRSSMaster.Age
		,JoinRSSMaster.JoiningDate
		,JoinRSSMaster.StatusID
		,(CASE WHEN @PrefLangID=@Marathi THEN JRStatus.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN JRStatus.CodeForDisplayHindi
			ELSE JRStatus.CodeForDisplay END) AS StatusCode
		,JoinRSSMaster.StatusDate
		,JoinRSSMaster.StatusRemark
		,JoinRSSMaster.Address
		,JoinRSSMaster.CityName
		,JoinRSSMaster.DistrictName
		,JoinRSSMaster.StateName
		,JoinRSSMaster.Country
		,JoinRSSMaster.Occupation
		,JoinRSSMaster.Remark
		,JoinRSSMaster.JRSRemark
		,JRBhaag.GeoUnitName AS BhaagName
		,JRShahar.GeoUnitName AS ShaharName
		,JRNagar.GeoUnitName AS NagarName
		,JRStatus.DisplaySequence AS StatusDisplaySequence
	INTO #Temp
	FROM JoinRSSMaster WITH(NOLOCK) 
	LEFT JOIN GeoUnitMaster JRBhaag WITH(NOLOCK) ON JRBhaag.GeoUnitID=JoinRSSMaster.BhaagID
	LEFT JOIN GeoUnitMaster JRShahar WITH(NOLOCK) ON JRShahar.GeoUnitID=JoinRSSMaster.ShaharID
	LEFT JOIN GeoUnitMaster JRNagar WITH(NOLOCK) ON JRNagar.GeoUnitID=JoinRSSMaster.NagarID

	LEFT JOIN StaticMaster Gender WITH(NOLOCK) ON Gender.PraantID=@PraantID AND Gender.StaticID=JoinRSSMaster.GenderID
	LEFT JOIN StaticMaster JRStatus WITH(NOLOCK) ON JRStatus.PraantID=@PraantID AND JRStatus.StaticID=JoinRSSMaster.StatusID
	WHERE ((@MyDaayitvaLevelName='Kshetra' AND JRBhaag.ParentKshetraID=@MyDaayitvaGeoUnitID)
		OR (@MyDaayitvaLevelName='Praant' AND JRBhaag.ParentPraantID=@MyDaayitvaGeoUnitID)
		OR (@MyDaayitvaLevelName='Mahaanagar' AND JRBhaag.ParentMahaanagarID=@MyDaayitvaGeoUnitID)
		OR (@MyDaayitvaLevelName='Vibhaag' AND JRBhaag.ParentVibhaagID=@MyDaayitvaGeoUnitID)
		OR (@MyDaayitvaLevelName='Bhaag' AND JRBhaag.GeoUnitID=@MyDaayitvaGeoUnitID)
		OR (@MyDaayitvaLevelName='Shahar' AND JRShahar.GeoUnitID=@MyDaayitvaGeoUnitID)
		OR (@MyDaayitvaLevelName='Nagar' AND JRNagar.GeoUnitID=@MyDaayitvaGeoUnitID)
		)
		AND (JoinRSSMaster.Name LIKE CONCAT('%',@iSearchCriteria,'%') 
			OR JoinRSSMaster.Name LIKE CONCAT('%',@iSearchCriteria,'%')
			OR ISNULL(@iSearchCriteria,'')='')
		AND (JoinRSSMaster.StatusID=@iStatusID OR @iStatusID IS NULL)
		AND (JoinRSSMaster.JoiningDate>=@JDFrom OR @JDFrom IS NULL)
		AND (JoinRSSMaster.JoiningDate<=@JDTo OR @JDTo IS NULL)

	-- Join RSS details
	IF ISNULL(@iSearchCriteria,'')='' AND @iGeoUnitID IS NULL AND @iStatusID IS NULL 
		AND ISNULL(@iJoiningDateFrom,'')='' AND ISNULL(@iJoiningDateTo,'')=''
		SELECT * FROM #Temp WHERE 1=2
	ELSE
		SELECT * FROM #Temp ORDER BY JoiningDate DESC

	-- Join RSS - Status-wise grouping
	SELECT TT.StatusID
		,TT.StatusCode
		,TT.StatusDisplaySequence
		,SUM(CASE WHEN TT.GenderID=@GenderIDFemale THEN 1 ELSE 0 END) AS FemaleCount
		,SUM(CASE WHEN TT.GenderID=@GenderIDMale THEN 1 ELSE 0 END) AS MaleCount
	FROM #Temp TT 
	GROUP BY TT.StatusID,TT.StatusCode,TT.StatusDisplaySequence --,TT.GenderID
	ORDER BY TT.StatusDisplaySequence

	DROP TABLE #Temp
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Join RSS Data
-- ======================================================
ALTER PROCEDURE [dbo].[spGetJoinRSSDataForApp]
	@iAppUserID INT=NULL
	,@iJoinRSSID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iPrefLangID INT, @iMarathi INT, @iHindi INT,@iMyDaayitvaGeoUnitID INT;
	DECLARE @iMyDaayitvaLevelName NVARCHAR(20);
	DECLARE @iJDFrom DATE, @iJDTo DATE;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iPrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iMarathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @iHindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT JoinRSSMaster.JoinRSSID
		,JoinRSSMaster.PraantID
		,JoinRSSMaster.Name
		,JoinRSSMaster.MobileNumber
	        ,JoinRSSMaster.Email
	        ,JoinRSSMaster.Address
		,JoinRSSMaster.GenderID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN Gender.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN Gender.CodeForDisplayHindi
			ELSE Gender.CodeForDisplay END) AS GenderCode
	        ,JoinRSSMaster.CityName
	        ,JoinRSSMaster.DistrictName
	        ,JoinRSSMaster.StateName
	        ,JoinRSSMaster.Country
		,JoinRSSMaster.Age
	        ,JoinRSSMaster.Occupation
	        ,JoinRSSMaster.Remark
		,JoinRSSMaster.JoiningDate
	        ,JoinRSSMaster.BhaagID
		,JRBhaag.GeoUnitName AS BhaagName
	        ,JoinRSSMaster.ShaharID
		,JRShahar.GeoUnitName AS ShaharName
	        ,JoinRSSMaster.NagarID
		,JRNagar.GeoUnitName AS NagarName
		,JoinRSSMaster.StatusID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN JRStatus.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN JRStatus.CodeForDisplayHindi
			ELSE JRStatus.CodeForDisplay END) AS StatusCode
		,JoinRSSMaster.StatusDate
		,JoinRSSMaster.StatusRemark
		,JoinRSSMaster.JRSRemark
	FROM JoinRSSMaster WITH(NOLOCK) 
	LEFT JOIN GeoUnitMaster JRBhaag WITH(NOLOCK) ON JRBhaag.GeoUnitID=JoinRSSMaster.BhaagID
	LEFT JOIN GeoUnitMaster JRShahar WITH(NOLOCK) ON JRShahar.GeoUnitID=JoinRSSMaster.ShaharID
	LEFT JOIN GeoUnitMaster JRNagar WITH(NOLOCK) ON JRNagar.GeoUnitID=JoinRSSMaster.NagarID
	LEFT JOIN StaticMaster Gender WITH(NOLOCK) ON Gender.PraantID=@iPraantID AND Gender.StaticID=JoinRSSMaster.GenderID
	LEFT JOIN StaticMaster JRStatus WITH(NOLOCK) ON JRStatus.PraantID=@iPraantID AND JRStatus.StaticID=JoinRSSMaster.StatusID
	WHERE JoinRSSMaster.JoinRSSID=@iJoinRSSID;

	/* JoinRSS Status History */
	SELECT JoinRSSStatusHistory.JoinRSSStatusHistoryID
		,JoinRSSStatusHistory.PraantID
		,JoinRSSStatusHistory.JoinRSSID
		,JoinRSSStatusHistory.StatusID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN JRStatus.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN JRStatus.CodeForDisplayHindi
			ELSE JRStatus.CodeForDisplay END) AS StatusCode
		,JoinRSSStatusHistory.StatusRemark
		,JoinRSSStatusHistory.StatusDate
	FROM JoinRSSStatusHistory WITH(NOLOCK) 
	LEFT JOIN StaticMaster JRStatus WITH(NOLOCK) ON JRStatus.PraantID=@iPraantID AND JRStatus.StaticID=JoinRSSStatusHistory.StatusID
	WHERE JoinRSSStatusHistory.JoinRSSID=@iJoinRSSID
	UNION
	SELECT 0,@iPraantID,@iJoinRSSID,StatusID
		,(CASE WHEN @iPrefLangID=@iMarathi THEN JRStatus.CodeForDisplayMarathi
			WHEN @iPrefLangID=@iHindi THEN JRStatus.CodeForDisplayHindi
			ELSE JRStatus.CodeForDisplay END) AS StatusCode
		,JoinRSSMaster.JRSRemark
		,JoinRSSMaster.JoiningDate AS StatusDate
	FROM JoinRSSMaster WITH(NOLOCK)
	LEFT JOIN StaticMaster JRStatus WITH(NOLOCK) ON JRStatus.PraantID=@iPraantID AND JRStatus.StaticID=JoinRSSMaster.StatusID
	WHERE JoinRSSID=@iJoinRSSID
	ORDER BY StatusDate, StatusID;

END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Join RSS For App
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveJoinRSSForApp]
	@iJoinRSSID INT = NULL
	,@iPraantID INT = NULL
	,@iName NVARCHAR(50) = NULL
	,@iMobileNumber NVARCHAR(30) = NULL
	,@iEmail NVARCHAR(50) = NULL
	,@iAddress NVARCHAR(200) = NULL
	,@iGenderID INT = NULL
	,@iCityName NVARCHAR(50) = NULL
	,@iDistrictName NVARCHAR(50) = NULL
	,@iStateName NVARCHAR(50) = NULL
	,@iCountry NVARCHAR(50) = NULL
	,@iAge NVARCHAR(20) = NULL
	,@iOccupation NVARCHAR(100) = NULL
	,@iRemark NVARCHAR(200) = NULL
	,@iJoiningDate NVARCHAR(10) = NULL
	,@iBhaagID INT = NULL
	,@iShaharID INT = NULL
	,@iNagarID INT = NULL
	,@iStatusID INT = NULL
	,@iStatusRemark NVARCHAR(200) = NULL
	,@iStatusDate NVARCHAR(10) = NULL
	,@iJRSRemark NVARCHAR(200) = NULL
	,@iModifiedBy INT = NULL
	,@oJoinRSSID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iJoinDate DATE, @iStatusDte DATE, @iLastStatusDate DATE;
	DECLARE @iLastStatusID INT;
	DECLARE @iLastStatusRemark NVARCHAR(200);
	IF (@iJoiningDate IS NULL) 
	BEGIN
		SET @iJoinDate=NULL;
	END
	ELSE 
	BEGIN
		SET @iJoinDate=CONVERT(DATE,CONCAT(SUBSTRING(@iJoiningDate,1,4), '-', SUBSTRING(@iJoiningDate,6,2), '-', SUBSTRING(@iJoiningDate,9,2)));
	END 
	IF @iStatusDate IS NULL 
	BEGIN
		SET @iStatusDte=NULL;
	END
	ELSE 
	BEGIN
		SET @iStatusDte=CONVERT(DATE,CONCAT(SUBSTRING(@iStatusDate,1,4), '-', SUBSTRING(@iStatusDate,6,2), '-', SUBSTRING(@iStatusDate,9,2)));
	END

	IF(@iJoinRSSID > 0) 
	BEGIN
		SET @iLastStatusID=(SELECT StatusID FROM JoinRSSMaster WITH(NOLOCK) WHERE JoinRSSID=@iJoinRSSID);
		SET @iLastStatusRemark=(SELECT StatusRemark FROM JoinRSSMaster WITH(NOLOCK) WHERE JoinRSSID=@iJoinRSSID);
		SET @iLastStatusDate=(SELECT StatusDate FROM JoinRSSMaster WITH(NOLOCK) WHERE JoinRSSID=@iJoinRSSID);
		IF (@iLastStatusID!=@iStatusID OR @iLastStatusRemark!=@iStatusRemark) 
		BEGIN
			INSERT INTO JoinRSSStatusHistory(PraantID, JoinRSSID, StatusID, StatusRemark, StatusDate, ModifiedBy)
			VALUES (@iPraantID, @iJoinRSSID, @iLastStatusID, @iLastStatusRemark, @iLastStatusDate, @iModifiedBy);
		END 
		UPDATE JoinRSSMaster SET
			Name=@iName
			,MobileNumber=@iMobileNumber
			,Email=@iEmail
			,Address=@iAddress
			,GenderID=@iGenderID
			,CityName=@iCityName
			,DistrictName=@iDistrictName
			,StateName=@iStateName
			,Country=@iCountry
			,Age=@iAge
			,Occupation=@iOccupation
			,Remark=@iRemark
			,JoiningDate=@iJoinDate
			,BhaagID=@iBhaagID
			,ShaharID=@iShaharID
			,NagarID=@iNagarID
			,StatusID=@iStatusID
			,StatusRemark=@iStatusRemark
			,StatusDate=@iStatusDte
			,JRSRemark=@iJRSRemark
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE JoinRSSMaster.JoinRSSID=@iJoinRSSID; 

		SET @oJoinRSSID=@iJoinRSSID;
	END
	ELSE
	BEGIN

		IF(ISNULL(@iStatusID,0)=0)
		BEGIN
			SET @iStatusID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE EntityType='JoinRSSStatus'
				AND Code='RecordCreated' AND PraantID=@iPraantID AND IsActive=1);
		END

		INSERT INTO JoinRSSMaster(
			PraantID
			,Name
			,MobileNumber
			,Email
			,Address
			,GenderID
			,CityName
			,DistrictName
			,StateName
			,Country
			,Age
			,Occupation
			,Remark
			,JoiningDate
			,BhaagID
			,ShaharID
			,NagarID
			,StatusID
			,StatusRemark
			,StatusDate
			,JRSRemark
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iName
			,@iMobileNumber
			,@iEmail
			,@iAddress
			,@iGenderID
			,@iCityName
			,@iDistrictName
			,@iStateName
			,@iCountry
			,@iAge
			,@iOccupation
			,@iRemark
			,@iJoinDate
			,@iBhaagID
			,@iShaharID
			,@iNagarID
			,@iStatusID
			,@iStatusRemark
			,@iStatusDte
			,@iJRSRemark
			,@iModifiedBy            
		);
        
		SET @oJoinRSSID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 18-12-2022
-- Description:	For Deleting Join RSS record
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteJoinRSSForApp]
	@iJoinRSSID INT =NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		DELETE FROM JoinRSSMaster WHERE JoinRSSID=@iJoinRSSID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Basic Info
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakBasicInfo]
	@iSwayamsevakID INT =NULL
	,@iPraantID INT =NULL
	,@iFullName NVARCHAR(50) =NULL
	,@iMobileNumber NVARCHAR(50) =NULL
	,@iEmail NVARCHAR(50) =NULL
	,@iLinkedGeoUnitID INT =NULL
	,@iLinkedShaakhaaID INT =NULL
	,@iCanUseApp BIT =NULL
	,@iModifiedBy INT =NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iPrefLngDefault INT;
	IF EXISTS (SELECT 1 FROM SwayamsevakMaster WITH(NOLOCK) WHERE MobileNumber=@iMobileNumber 
		AND SwayamsevakID!=@iSwayamsevakID AND IsActive=1) 
	BEGIN
		-- Select 'Mobile Number Must Be Unique' MSG
		SET @oSwayamsevakID=-12;
		RETURN 
	END

	IF(@iSwayamsevakID > 0) 
	BEGIN
		UPDATE SwayamsevakMaster SET
			SwayamsevakMaster.FullName=@iFullName
			,SwayamsevakMaster.MobileNumber=@iMobileNumber
			,SwayamsevakMaster.Email=@iEmail
			,SwayamsevakMaster.LinkedGeoUnitID=@iLinkedGeoUnitID
			,SwayamsevakMaster.LinkedShaakhaaID=@iLinkedShaakhaaID
			,SwayamsevakMaster.CanUseApp=@iCanUseApp
			,SwayamsevakMaster.AppPassword=(CASE WHEN @iCanUseApp=1 THEN 
				(CASE WHEN SwayamsevakMaster.AppPassword IS NULL THEN 'abcd' ELSE SwayamsevakMaster.AppPassword END) 
				ELSE NULL END)
			,SwayamsevakMaster.ModifiedDate=GETDATE()
			,SwayamsevakMaster.ModifiedBy=@iModifiedBy
		WHERE SwayamsevakMaster.SwayamsevakID=@iSwayamsevakID; 

		SET @oSwayamsevakID=@iSwayamsevakID;
	END
	ELSE
	BEGIN
		SET @iPrefLngDefault=(SELECT StaticID FROM StaticMaster WHERE PraantID=@iPraantID AND EntityType='PreferredLanguage' AND Code='Marathi');

		INSERT INTO SwayamsevakMaster(
			PraantID
			,FullName
			,MobileNumber
			,Email
			,LinkedGeoUnitID
			,LinkedShaakhaaID
			,PreferredLanguageID
			,AppPassword
			,CanUseApp
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iFullName
			,@iMobileNumber
			,@iEmail
			,@iLinkedGeoUnitID
			,@iLinkedShaakhaaID
			,@iPrefLngDefault
			,(CASE WHEN @iCanUseApp=1 THEN 'abcd' ELSE null END)
			,@iCanUseApp
			,@iModifiedBy            
		);
        
		SET @oSwayamsevakID=SCOPE_IDENTITY()
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Other Info
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakOtherInfo]
	@iSwayamsevakID INT =NULL
	,@iPraantID INT=NULL
	,@iCurrentAddressLine1 NVARCHAR(50)=NULL
	,@iCurrentAddressLine2 NVARCHAR(50)=NULL
	,@iCurrentGraamName NVARCHAR(50)=NULL
	,@iCurrentPostOffice NVARCHAR(50)=NULL
	,@iCurrentDistrictID INT=NULL
	,@iCurrentPinCode NVARCHAR(10)=NULL
	,@iCurrentStateID INT=NULL
	,@iPermanentAddressLine1 NVARCHAR(50)=NULL
	,@iPermanentAddressLine2 NVARCHAR(50)=NULL
	,@iPermanentGraamName NVARCHAR(50)=NULL
	,@iPermanentPostOffice NVARCHAR(50)=NULL
	,@iPermanentDistrictID INT=NULL
	,@iPermanentPinCode NVARCHAR(10)=NULL
	,@iPermanentStateID INT=NULL
	,@iBloodGroupID INT=NULL
	,@iMotherTongueID INT=NULL
	,@iMotherTongueCode NVARCHAR(20)=NULL
	,@iBirthDate NVARCHAR(10)=NULL
	,@iSanghaPraveshYear INT=NULL
	,@iFacebookUsage NVARCHAR(20)=NULL
	,@iTwitterUsage NVARCHAR(20)=NULL
	,@iKooUsage NVARCHAR(20)=NULL
	,@iInstagramUsage NVARCHAR(20)=NULL
	,@iIsPratidnyit BIT=NULL
	,@iPratidnyaYear INT=NULL
	,@iHasCap BIT=NULL
	,@iHasShirt BIT=NULL
	,@iHasPant BIT=NULL
	,@iHasBelt BIT=NULL
	,@iHasShoes BIT=NULL
	,@iHasSocks BIT=NULL
	,@iHasDanda BIT=NULL
	,@iHasShaakhaaSanchaalanExperience BIT=NULL
	,@iHasBaalShaakhaaExperience BIT=NULL
	,@iHasTarunVidyaarthiShaakhaaExperience BIT=NULL
	,@iHasTarunVyavasaayeeShaakhaaExperience BIT=NULL
	,@iHasProudhaVyavasaayeeShaakhaaExperience BIT=NULL
	,@iShaakhaaExperienceYearID INT=NULL
	,@iHasShaakhaaOpeningExperience BIT=NULL
	,@iHasBaalShaakhaaOpeningExperience BIT=NULL
	,@iHasTarunVidyaarthiShaakhaaOpeningExperience BIT=NULL
	,@iHasTarunVyavasaayeeShaakhaaOpeningExperience BIT=NULL
	,@iHasProudhaVyavasaayeeShaakhaaOpeningExperience BIT=NULL

	,@iHas2WVehicle BIT=NULL
	,@iHas3WVehicle BIT=NULL
	,@iHas4WVehicle BIT=NULL
	,@iHasVehicleDriver BIT=NULL
	,@iAreaOfInterestIDs NVARCHAR(20)=NULL
	,@iAreaOfExpertiseIDs NVARCHAR(20)=NULL
	,@iSecondaryMobileNumber NVARCHAR(20)=NULL
	,@iOfficePhoneNumber NVARCHAR(20)=NULL
	,@iHomePhoneNumber NVARCHAR(20)=NULL
	,@iWhatsAppNumber NVARCHAR(20)=NULL
	,@iSecondaryEmail NVARCHAR(50)=NULL
	,@iFacebookPage NVARCHAR(100)=NULL
	,@iTwitterHandle NVARCHAR(50)=NULL
	,@iInstagramHandle NVARCHAR(50)=NULL
	,@iKooHandle NVARCHAR(50)=NULL

	,@iMaxDaayitva NVARCHAR(50)=NULL
	,@iHasBeenVistaarak BIT=NULL
	,@iHasBeenPrachaarak BIT=NULL
	,@iVistaarakWeekCount INT=NULL
	,@iVistaarakMonthCount INT=NULL
	,@iVistaarakYearCount INT=NULL
	,@iPrachaarakYearCount INT=NULL

	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iiBirthDate DATE;
	DECLARE @iMotherTongueOtherID INT;
	DECLARE @iiMotherTongueCode NVARCHAR(20);

	SET @iMotherTongueOtherID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='MotherTongue' AND Code='Other');
	SET @iiMotherTongueCode=(SELECT Code FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='MotherTongue' AND StaticID=@iMotherTongueID);
	SET @oSwayamsevakID=@iSwayamsevakID;
    
	IF EXISTS(SELECT 1 FROM AddressMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID) 
	BEGIN
		UPDATE AddressMaster SET
			PraantID=@iPraantID
			,CurrentAddressLine1=@iCurrentAddressLine1
			,CurrentAddressLine2=@iCurrentAddressLine2
			,CurrentGraamName=@iCurrentGraamName
			,CurrentPostOffice=@iCurrentPostOffice
			,CurrentDistrictID=@iCurrentDistrictID
			,CurrentPinCode=@iCurrentPinCode
			,CurrentStateID=@iCurrentStateID
			,PermanentAddressLine1=@iPermanentAddressLine1
			,PermanentAddressLine2=@iPermanentAddressLine2
			,PermanentGraamName=@iPermanentGraamName
			,PermanentPostOffice=@iPermanentPostOffice
			,PermanentDistrictID=@iPermanentDistrictID
			,PermanentPinCode=@iPermanentPinCode
			,PermanentStateID=@iPermanentStateID
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakID=@iSwayamsevakID;
	END
	ELSE
	BEGIN
		INSERT INTO AddressMaster (
			PraantID
			,SwayamsevakID
			,CurrentAddressLine1
			,CurrentAddressLine2
			,CurrentGraamName
			,CurrentPostOffice
			,CurrentDistrictID
			,CurrentPinCode
			,CurrentStateID
			,PermanentAddressLine1
			,PermanentAddressLine2
			,PermanentGraamName
			,PermanentPostOffice
			,PermanentDistrictID
			,PermanentPinCode
			,PermanentStateID
			,ModifiedBy
		)
		VALUES (
			@iPraantID
			,@iSwayamsevakID
			,@iCurrentAddressLine1
			,@iCurrentAddressLine2
			,@iCurrentGraamName
			,@iCurrentPostOffice
			,@iCurrentDistrictID
			,@iCurrentPinCode
			,@iCurrentStateID
			,@iPermanentAddressLine1
			,@iPermanentAddressLine2
			,@iPermanentGraamName
			,@iPermanentPostOffice
			,@iPermanentDistrictID
			,@iPermanentPinCode
			,@iPermanentStateID
			,@iModifiedBy
		);
	END

	IF ISNULL(@iBirthDate,'') = ''
	BEGIN
	SET @iiBirthDate=NULL
	END
	ELSE
	BEGIN
	/* iBirthDate should be in DD-MM-YYYY format */
	SET @iiBirthDate=CONVERT(DATE,CONCAT(SUBSTRING(@iBirthDate,7,4), '-', SUBSTRING(@iBirthDate,4,2), '-', SUBSTRING(@iBirthDate,1,2)));
	END

	IF EXISTS(SELECT 1 FROM SwayamsevakOtherInfo WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID) 
	BEGIN
		UPDATE SwayamsevakOtherInfo SET
			PraantID=@iPraantID
			,BloodGroupID=@iBloodGroupID
			,MotherTongueID=@iMotherTongueID
			,MotherTongueCode=(CASE WHEN @iMotherTongueID!=@iMotherTongueOtherID THEN @iiMotherTongueCode ELSE @iMotherTongueCode END)
			,BirthDate=@iiBirthDate
			,SanghaPraveshYear=@iSanghaPraveshYear
			,FacebookUsage=@iFacebookUsage
			,TwitterUsage=@iTwitterUsage
			,KooUsage=@iKooUsage
			,InstagramUsage=@iInstagramUsage
			,IsPratidnyit=@iIsPratidnyit
			,PratidnyaYear=@iPratidnyaYear
			,IsGanaveshComplete=IIF((@iHasCap=1 AND @iHasShirt=1 AND @iHasPant=1 AND @iHasBelt=1 AND @iHasShoes=1 AND @iHasSocks=1),1,0)
			,HasCap=@iHasCap
			,HasShirt=@iHasShirt
			,HasPant=@iHasPant
			,HasBelt=@iHasBelt
			,HasShoes=@iHasShoes
			,HasSocks=@iHasSocks
			,HasDanda=@iHasDanda

			,HasShaakhaaSanchaalanExperience=@iHasShaakhaaSanchaalanExperience
			,HasBaalShaakhaaExperience=@iHasBaalShaakhaaExperience
			,HasTarunVidyaarthiShaakhaaExperience=@iHasTarunVidyaarthiShaakhaaExperience
			,HasTarunVyavasaayeeShaakhaaExperience=@iHasTarunVyavasaayeeShaakhaaExperience
			,HasProudhaVyavasaayeeShaakhaaExperience=@iHasProudhaVyavasaayeeShaakhaaExperience
			,ShaakhaaExperienceYearID=@iShaakhaaExperienceYearID
			,HasShaakhaaOpeningExperience=@iHasShaakhaaOpeningExperience
			,HasBaalShaakhaaOpeningExperience=@iHasBaalShaakhaaOpeningExperience
			,HasTarunVidyaarthiShaakhaaOpeningExperience=@iHasTarunVidyaarthiShaakhaaOpeningExperience
			,HasTarunVyavasaayeeShaakhaaOpeningExperience=@iHasTarunVyavasaayeeShaakhaaOpeningExperience
			,HasProudhaVyavasaayeeShaakhaaOpeningExperience=@iHasProudhaVyavasaayeeShaakhaaOpeningExperience

			,Has2WVehicle=@iHas2WVehicle
			,Has3WVehicle=@iHas3WVehicle
			,Has4WVehicle=@iHas4WVehicle
			,HasVehicleDriver=@iHasVehicleDriver
			,AreaOfInterestIDs=@iAreaOfInterestIDs
			,AreaOfExpertiseIDs=@iAreaOfExpertiseIDs
			,SecondaryMobileNumber=@iSecondaryMobileNumber
			,OfficePhoneNumber=@iOfficePhoneNumber
			,HomePhoneNumber=@iHomePhoneNumber
			,WhatsAppNumber=@iWhatsAppNumber
			,SecondaryEmail=@iSecondaryEmail
			,FacebookPage=@iFacebookPage
			,TwitterHandle=@iTwitterHandle
			,InstagramHandle=@iInstagramHandle
			,KooHandle=@iKooHandle

			,MaxDaayitva=@iMaxDaayitva
			,HasBeenVistaarak=@iHasBeenVistaarak
			,HasBeenPrachaarak=@iHasBeenPrachaarak
			,VistaarakWeekCount=@iVistaarakWeekCount
			,VistaarakMonthCount=@iVistaarakMonthCount
			,VistaarakYearCount=@iVistaarakYearCount
			,PrachaarakYearCount=@iPrachaarakYearCount

			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakID=@iSwayamsevakID;
	END
	ELSE
	BEGIN
		INSERT INTO SwayamsevakOtherInfo(
			PraantID
			,SwayamsevakID
			,BloodGroupID
			,MotherTongueID
			,MotherTongueCode
			,BirthDate
			,SanghaPraveshYear
			,FacebookUsage
			,TwitterUsage
			,KooUsage
			,InstagramUsage
			,IsPratidnyit
			,PratidnyaYear
			,IsGanaveshComplete
			,HasCap
			,HasShirt
			,HasPant
			,HasBelt
			,HasShoes
			,HasSocks
			,HasDanda

			,HasShaakhaaSanchaalanExperience
			,HasBaalShaakhaaExperience
			,HasTarunVidyaarthiShaakhaaExperience
			,HasTarunVyavasaayeeShaakhaaExperience
			,HasProudhaVyavasaayeeShaakhaaExperience
			,ShaakhaaExperienceYearID
			,HasShaakhaaOpeningExperience
			,HasBaalShaakhaaOpeningExperience
			,HasTarunVidyaarthiShaakhaaOpeningExperience
			,HasTarunVyavasaayeeShaakhaaOpeningExperience
			,HasProudhaVyavasaayeeShaakhaaOpeningExperience

			,Has2WVehicle
			,Has3WVehicle
			,Has4WVehicle
			,HasVehicleDriver
			,AreaOfInterestIDs
			,AreaOfExpertiseIDs
			,SecondaryMobileNumber
			,OfficePhoneNumber
			,HomePhoneNumber
			,WhatsAppNumber
			,SecondaryEmail
			,FacebookPage
			,TwitterHandle
			,InstagramHandle
			,KooHandle

			,MaxDaayitva
			,HasBeenVistaarak
			,HasBeenPrachaarak
			,VistaarakWeekCount
			,VistaarakMonthCount
			,VistaarakYearCount
			,PrachaarakYearCount

			,ModifiedBy
		)
		VALUES(
			@iPraantID
			,@iSwayamsevakID
			,@iBloodGroupID
			,@iMotherTongueID
			,(CASE WHEN @iMotherTongueID!=@iMotherTongueOtherID THEN @iiMotherTongueCode ELSE @iMotherTongueCode END)
			,@iiBirthDate
			,@iSanghaPraveshYear
			,@iFacebookUsage
			,@iTwitterUsage
			,@iKooUsage
			,@iInstagramUsage
			,@iIsPratidnyit
			,@iPratidnyaYear
			,IIF(@iHasCap=1 AND @iHasShirt=1 AND @iHasPant=1 AND @iHasBelt=1 AND @iHasShoes=1 AND @iHasSocks=1,1,0)
			,@iHasCap
			,@iHasShirt
			,@iHasPant
			,@iHasBelt
			,@iHasShoes
			,@iHasSocks
			,@iHasDanda

			,@iHasShaakhaaSanchaalanExperience
			,@iHasBaalShaakhaaExperience
			,@iHasTarunVidyaarthiShaakhaaExperience
			,@iHasTarunVyavasaayeeShaakhaaExperience
			,@iHasProudhaVyavasaayeeShaakhaaExperience
			,@iShaakhaaExperienceYearID
			,@iHasShaakhaaOpeningExperience
			,@iHasBaalShaakhaaOpeningExperience
			,@iHasTarunVidyaarthiShaakhaaOpeningExperience
			,@iHasTarunVyavasaayeeShaakhaaOpeningExperience
			,@iHasProudhaVyavasaayeeShaakhaaOpeningExperience

			,@iHas2WVehicle
			,@iHas3WVehicle
			,@iHas4WVehicle
			,@iHasVehicleDriver
			,@iAreaOfInterestIDs
			,@iAreaOfExpertiseIDs
			,@iSecondaryMobileNumber
			,@iOfficePhoneNumber
			,@iHomePhoneNumber
			,@iWhatsAppNumber
			,@iSecondaryEmail
			,@iFacebookPage
			,@iTwitterHandle
			,@iInstagramHandle
			,@iKooHandle

			,@iMaxDaayitva
			,@iHasBeenVistaarak
			,@iHasBeenPrachaarak
			,@iVistaarakWeekCount
			,@iVistaarakMonthCount
			,@iVistaarakYearCount
			,@iPrachaarakYearCount

			,@iModifiedBy
		);
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Sangha Shikshan
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakSanghaShikshan]
	@iSwayamsevakID INT =NULL
	,@iPraantID INT=NULL
	,@iPraathamikYear INT=NULL
	,@iPrathamVarshaYear INT=NULL
	,@iDwitiyaVarshaYear INT=NULL
	,@iTrutiyaVarshaYear INT=NULL
	,@iYearsAsPraathamikShikshak INT=NULL
	,@iYearsAsPrathamVarshaShikshak INT=NULL
	,@iYearsAsDwitiyaVarshaShikshak INT=NULL
	,@iYearsAsTrutiyaVarshaShikshak INT=NULL
	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	SET @oSwayamsevakID=@iSwayamsevakID;
	IF EXISTS(SELECT 1 FROM SwayamsevakSanghaShikshan WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID) 
	BEGIN
		UPDATE SwayamsevakSanghaShikshan SET
			PraathamikYear=@iPraathamikYear
			,PrathamVarshaYear=@iPrathamVarshaYear
			,DwitiyaVarshaYear=@iDwitiyaVarshaYear
			,TrutiyaVarshaYear=@iTrutiyaVarshaYear
			,YearsAsPraathamikShikshak=@iYearsAsPraathamikShikshak
			,YearsAsPrathamVarshaShikshak=@iYearsAsPrathamVarshaShikshak
			,YearsAsDwitiyaVarshaShikshak=@iYearsAsDwitiyaVarshaShikshak
			,YearsAsTrutiyaVarshaShikshak=@iYearsAsTrutiyaVarshaShikshak
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakID=@iSwayamsevakID;
	END
	ELSE
	BEGIN
		INSERT INTO SwayamsevakSanghaShikshan(
			PraantID
			,SwayamsevakID
			,PraathamikYear
			,PrathamVarshaYear
			,DwitiyaVarshaYear
			,TrutiyaVarshaYear
			,YearsAsPraathamikShikshak
			,YearsAsPrathamVarshaShikshak
			,YearsAsDwitiyaVarshaShikshak
			,YearsAsTrutiyaVarshaShikshak
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iSwayamsevakID
			,@iPraathamikYear
			,@iPrathamVarshaYear
			,@iDwitiyaVarshaYear
			,@iTrutiyaVarshaYear
			,@iYearsAsPraathamikShikshak
			,@iYearsAsPrathamVarshaShikshak
			,@iYearsAsDwitiyaVarshaShikshak
			,@iYearsAsTrutiyaVarshaShikshak
			,@iModifiedBy);
	END 

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Shaaririk Vishay
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakShaaririkVishay]
	@iSwayamsevakID INT=NULL
	,@iPraantID INT=NULL
	,@iShaaririkVishayCode NVARCHAR(20)=NULL
	,@iVishayFamiliarity INT=NULL
	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iShaaririkVishayID INT
	SET @oSwayamsevakID=@iSwayamsevakID;
	SET @iShaaririkVishayID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='ShaaririkVishay' AND Code=@iShaaririkVishayCode);
    
	IF EXISTS(SELECT 1 FROM SwayamsevakShaaririkVishay WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID AND ShaaririkVishayID=@iShaaririkVishayID) 
	BEGIN
		UPDATE SwayamsevakShaaririkVishay SET
			VishayFamiliarity=@iVishayFamiliarity
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakID=@iSwayamsevakID AND ShaaririkVishayID=@iShaaririkVishayID
	END
	ELSE
	BEGIN
		INSERT INTO SwayamsevakShaaririkVishay(
			PraantID
			,SwayamsevakID
			,ShaaririkVishayID
			,VishayFamiliarity
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iSwayamsevakID
			,@iShaaririkVishayID
			,@iVishayFamiliarity
			,@iModifiedBy);
	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Ghosh Vishay
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakGhoshVishay]
	@iSwayamsevakID INT =NULL
	,@iPraantID INT=NULL
	,@iVaadyaCode NVARCHAR(20)=NULL
	,@iVaadyaFamiliarity INT=NULL
	,@iRachanaaCount INT=NULL
	,@iIsUnderstandLipi BIT=NULL
	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iVaadyaID INT
	SET @oSwayamsevakID=@iSwayamsevakID;
	SET @iVaadyaID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='GhoshVishay' AND Code=@iVaadyaCode);
    
	IF EXISTS(SELECT 1 FROM SwayamsevakGhoshVishay WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID AND VaadyaID=@iVaadyaID) 
	BEGIN
		UPDATE SwayamsevakGhoshVishay SET
			VaadyaFamiliarity=@iVaadyaFamiliarity
			,RachanaaCount=@iRachanaaCount
			,IsUnderstandLipi=@iIsUnderstandLipi
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakID=@iSwayamsevakID AND VaadyaID=@iVaadyaID;
	END
	ELSE
	BEGIN
		INSERT INTO SwayamsevakGhoshVishay(
			PraantID
			,SwayamsevakID
			,VaadyaID
			,VaadyaFamiliarity
			,RachanaaCount
			,IsUnderstandLipi
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iSwayamsevakID
			,@iVaadyaID
			,@iVaadyaFamiliarity
			,@iRachanaaCount
			,@iIsUnderstandLipi
			,@iModifiedBy);
	END   

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Occupation
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakOccupation]
	@iSwayamsevakID INT =NULL
	,@iPraantID INT=NULL
	,@iOccupationCategoryID INT =NULL

	,@iEducationUniversityID INT=NULL
	,@iEducationUniversityName NVARCHAR(100)=NULL
	,@iEducationInstitutionID INT=NULL
	,@iEducationInstitutionName NVARCHAR(100)=NULL
	,@iEducationStandardID INT=NULL
	,@iEducationStandardName NVARCHAR(50)=NULL

	,@iEducationProgramID INT=NULL
	,@iEducationProgramName NVARCHAR(100)=NULL

	,@iEducationCourseID INT=NULL
	,@iEducationCourseName NVARCHAR(100)=NULL
    	,@iEducationExpectedCompletionYear INT =NULL

	,@iSchoolJuniorCollegeName NVARCHAR(100)=NULL
	,@iJuniorCollegeProgramName NVARCHAR(50)=NULL

	,@iGovernmentDepartment NVARCHAR(50)=NULL
	,@iDesignation NVARCHAR(50)=NULL
	,@iOfficeLocation NVARCHAR(50) =NULL
	,@iWeeklyOffDayIDs NVARCHAR(20)=NULL
	,@iWeeklyOffCycleID INT=NULL
	,@iIsShiftDuty BIT=NULL
 
	,@iOfficeTimingFrom NVARCHAR(20) =NULL
	,@iOfficeTimingTo NVARCHAR(20) =NULL
	,@iOrganizationName NVARCHAR(50) =NULL
	,@iIndustryVertical NVARCHAR(50) =NULL
	,@iOrganizationAtRetirement NVARCHAR(50) =NULL
	,@iDesignationAtRetirement NVARCHAR(50) =NULL
	,@iDepartmentAtRetirement NVARCHAR(50) =NULL
	,@iEducation NVARCHAR(50)=NULL

	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iUniversityIDOther INT, @iInstitutionIDOther INT, @iProgramIDOther INT, @iCourseIDOther INT, @iStandardIDOther INT;
	DECLARE @iUniversityIDOtherCorrespondance INT;
	SET @oSwayamsevakID=@iSwayamsevakID;
	SET @iUniversityIDOther=(SELECT EducationUniversityID FROM EducationUniversityMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND IsForDistanceLearning=0 AND UniversityName='Other');
	SET @iUniversityIDOtherCorrespondance=(SELECT EducationUniversityID FROM EducationUniversityMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND IsForDistanceLearning=1 AND UniversityName='Other');
	SET @iInstitutionIDOther=(SELECT EducationInstitutionID FROM EducationInstitutionMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EducationUniversityID=@iEducationUniversityID AND InstitutionName='Other');
	SET @iProgramIDOther=(SELECT EducationProgramID FROM EducationProgramMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EducationUniversityID=@iEducationUniversityID AND ProgramName='Other');
	SET @iCourseIDOther=(SELECT EducationCourseID FROM EducationCourseMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EducationUniversityID=@iEducationUniversityID AND CourseName='Other');
	SET @iStandardIDOther=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='SrCollegeStandard' AND Code='Other');
    
	IF EXISTS(SELECT 1 FROM SwayamsevakOccupation WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID) 
	BEGIN
		UPDATE SwayamsevakOccupation SET
			OccupationCategoryID=@iOccupationCategoryID
			,EducationUniversityID=@iEducationUniversityID
			,EducationUniversityName=
				(CASE WHEN @iEducationUniversityID IN (@iUniversityIDOther, @iUniversityIDOtherCorrespondance) THEN @iEducationUniversityName 
					ELSE (SELECT UniversityName FROM EducationUniversityMaster WHERE EducationUniversityID=@iEducationUniversityID) END)
			,EducationInstitutionID=@iEducationInstitutionID
			,EducationInstitutionName=
				(CASE WHEN @iEducationInstitutionID=@iInstitutionIDOther THEN @iEducationInstitutionName 
					ELSE (SELECT InstitutionName FROM EducationInstitutionMaster WHERE EducationInstitutionID=@iEducationInstitutionID) END)
			,EducationProgramID=@iEducationProgramID
			,EducationProgramName=
				(CASE WHEN @iEducationProgramID=@iProgramIDOther THEN @iEducationProgramName 
					ELSE (SELECT ProgramName FROM EducationProgramMaster WHERE EducationProgramID=@iEducationProgramID) END)
			,EducationCourseID=@iEducationCourseID
			,EducationCourseName=
				(CASE WHEN @iEducationCourseID=@iCourseIDOther THEN @iEducationCourseName 
					ELSE (SELECT CourseName FROM EducationCourseMaster WHERE EducationCourseID=@iEducationCourseID) END)

			,EducationStandardID=@iEducationStandardID
			,EducationStandardName=(CASE WHEN @iEducationStandardID=@iStandardIDOther THEN @iEducationStandardName 
					ELSE (SELECT Code FROM StaticMaster WHERE StaticID=@iEducationStandardID) END)

			,EducationExpectedCompletionYear=@iEducationExpectedCompletionYear
			,SchoolJuniorCollegeName=@iSchoolJuniorCollegeName
			,JuniorCollegeProgramName=@iJuniorCollegeProgramName
			,GovernmentDepartment=@iGovernmentDepartment
			,Designation=@iDesignation
			,OfficeLocation=@iOfficeLocation
			,WeeklyOffDayIDs=@iWeeklyOffDayIDs
			,WeeklyOffCycleID=@iWeeklyOffCycleID
			,IsShiftDuty=@iIsShiftDuty
			,OfficeTimingFrom=@iOfficeTimingFrom
			,OfficeTimingTo=@iOfficeTimingTo
			,OrganizationName=@iOrganizationName
			,IndustryVertical=@iIndustryVertical
			,OrganizationAtRetirement=@iORganizationAtRetirement
			,DesignationAtRetirement=@iDesignationAtRetirement
			,DepartmentAtRetirement=@iDepartmentAtRetirement
			,Education=@iEducation
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakID=@iSwayamsevakID;
	END
	ELSE
	BEGIN
		INSERT INTO SwayamsevakOccupation(
			PraantID
			,SwayamsevakID
			,OccupationCategoryID

			,EducationUniversityID
			,EducationUniversityName
			,EducationInstitutionID
			,EducationInstitutionName
			,EducationStandardID
			,EducationStandardName
			,EducationProgramID
			,EducationProgramName
			,EducationCourseID
			,EducationCourseName

			,EducationExpectedCompletionYear
			,SchoolJuniorCollegeName
			,JuniorCollegeProgramName
			,GovernmentDepartment
			,Designation
			,OfficeLocation
			,WeeklyOffDayIDs
			,WeeklyOffCycleID
			,IsShiftDuty
			,OfficeTimingFrom
			,OfficeTimingTo
			,OrganizationName
			,IndustryVertical
			,OrganizationAtRetirement
			,DesignationAtRetirement
			,DepartmentAtRetirement
			,Education
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iSwayamsevakID
			,@iOccupationCategoryID

			,@iEducationUniversityID
			,(CASE WHEN @iEducationUniversityID IN (@iUniversityIDOther, @iUniversityIDOtherCorrespondance) THEN @iEducationUniversityName 
				ELSE (SELECT UniversityName FROM EducationUniversityMaster WHERE EducationUniversityID=@iEducationUniversityID) END)
			,@iEducationInstitutionID
			,(CASE WHEN @iEducationInstitutionID=@iInstitutionIDOther THEN @iEducationInstitutionName 
				ELSE (SELECT InstitutionName FROM EducationInstitutionMaster WHERE EducationInstitutionID=@iEducationInstitutionID) END)
			,@iEducationStandardID
			,(CASE WHEN @iEducationStandardID=@iStandardIDOther THEN @iEducationStandardName 
					ELSE (SELECT Code FROM StaticMaster WHERE StaticID=@iEducationStandardID) END)
			,@iEducationProgramID
			,(CASE WHEN @iEducationProgramID=@iProgramIDOther THEN @iEducationProgramName 
				ELSE (SELECT ProgramName FROM EducationProgramMaster WHERE EducationProgramID=@iEducationProgramID) END)
			,@iEducationCourseID
			,(CASE WHEN @iEducationCourseID=@iCourseIDOther THEN @iEducationCourseName 
				ELSE (SELECT CourseName FROM EducationCourseMaster WHERE EducationCourseID=@iEducationCourseID) END)

			,@iEducationExpectedCompletionYear
			,@iSchoolJuniorCollegeName
			,@iJuniorCollegeProgramName
			,@iGovernmentDepartment
			,@iDesignation
			,@iOfficeLocation
			,@iWeeklyOffDayIDs
			,@iWeeklyOffCycleID
			,@iIsShiftDuty
			,@iOfficeTimingFrom
			,@iOfficeTimingTo
			,@iOrganizationName
			,@iIndustryVertical
			,@iOrganizationAtRetirement
			,@iDesignationAtRetirement
			,@iDepartmentAtRetirement
			,@iEducation
			,@iModifiedBy);
	END 

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Occupation
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakDaayitvaPageData]
	@iSwayamsevakID INT =NULL
	,@iMaxPastDaayitva NVARCHAR(100)=NULL
	,@iMaxPastDaayitvaFromYear INT=NULL
	,@iMaxPastDaayitvaToYear INT=NULL
	,@iHasBeenVistaarak BIT=NULL
	,@iVistaarakWeekCount INT=NULL
	,@iVistaarakMonthCount INT =NULL
	,@iVistaarakYearCount INT=NULL
	,@iHasBeenPrachaarak BIT=NULL
	,@iPrachaarakYearCount INT=NULL
	,@iMaxDaayitvaWhenPrachaarak NVARCHAR(100)=NULL
	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
	DECLARE @vPraantID INT
	SET @oSwayamsevakID=@iSwayamsevakID;
	IF NOT EXISTS(SELECT 1 FROM SwayamsevakOtherInfo WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID AND IsActive=1)
	BEGIN
		SET @vPraantID=(SELECT PraantID FROM SwayamsevakMaster WHERE SwayamsevakID=@iSwayamsevakID);
		INSERT INTO SwayamsevakOtherInfo(PraantID, SwayamsevakID)
		VALUES(@vPraantID, @iSwayamsevakID)
	END
	UPDATE SwayamsevakOtherInfo SET
		MaxDaayitva=@iMaxPastDaayitva
		,MaxPastDaayitvaFromYear=@iMaxPastDaayitvaFromYear
		,MaxPastDaayitvaToYear=@iMaxPastDaayitvaToYear
		,HasBeenVistaarak=@iHasBeenVistaarak
		,VistaarakWeekCount=@iVistaarakWeekCount
		,VistaarakMonthCount=@iVistaarakMonthCount
		,VistaarakYearCount=@iVistaarakYearCount
		,HasBeenPrachaarak=@iHasBeenPrachaarak
		,PrachaarakYearCount=@iPrachaarakYearCount
		,MaxDaayitvaWhenPrachaarak=@iMaxDaayitvaWhenPrachaarak
		,ModifiedBy=@iModifiedBy
		,ModifiedDate=GETDATE()
	WHERE SwayamsevakID=@iSwayamsevakID AND IsActive=1;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Swayamsevak Daayitva
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakDaayitva]
	@iSwayamsevakID INT =NULL
	,@iDaayitvaForID INT=NULL
	,@iLevelID INT=NULL
	,@iDaayitvaGeoUnitID INT=NULL
	,@iDaayitvaID INT=NULL
	,@iStartYear INT=NULL
	,@iEndYear INT=NULL
	,@iGatividhiID INT=NULL
	,@iAayaamID INT =NULL
	,@iSanghaPreritSansthaaID INT=NULL
	,@iSocialOrganizationName NVARCHAR(100)=NULL
	,@iOtherDesignation NVARCHAR(100)=NULL
	,@iOtherRemark NVARCHAR(100)=NULL
	,@iIsCurrent BIT=NULL
	,@iAreaOfOperationIDs NVARCHAR(100)=NULL
	,@iMainAreaOfOperationID INT=NULL
	,@iModifiedBy INT=NULL
	,@oSwayamsevakID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iPraantID INT, @iDaayitvaForSanghaPreritID INT, @iDaayitvaForOtherSocialID INT, @iOtherDaayitvaID INT, @iiDaayitvaID INT;
	SET @oSwayamsevakID=@iSwayamsevakID;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iSwayamsevakID);
	SET @iDaayitvaForSanghaPreritID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' 
		AND Code='SanghaPreritSansthaa' AND IsActive=1);
	SET @iDaayitvaForOtherSocialID=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' 
		AND Code='OtherSocialOrganization' AND IsActive=1);

	IF @iDaayitvaForID=@iDaayitvaForSanghaPreritID OR @iDaayitvaForID=@iDaayitvaForOtherSocialID 
	BEGIN
		SET @iOtherDaayitvaID=(SELECT SwayamsevakOtherDaayitvaID FROM SwayamsevakOtherDaayitva WITH(NOLOCK) 
			WHERE SwayamsevakID=@iSwayamsevakID AND IsActive=1 AND
			(SanghaPreritSansthaaID=@iSanghaPreritSansthaaID OR SocialOrganizationName=@iSocialOrganizationName));
		IF @iOtherDaayitvaID IS NOT NULL 
		BEGIN
			UPDATE SwayamsevakOtherDaayitva SET
				StartYear=@iStartYear
				,EndYear=@iEndYear
				,Designation=@iOtherDesignation
				,Remark=@iOtherRemark
				,IsCurrent=@iIsCurrent
				,AreaOfOperationIDs=@iAreaOfOperationIDs
				,MainAreaOfOperationID=@iMainAreaOfOperationID
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE SwayamsevakOtherDaayitvaID=@iOtherDaayitvaID
		END
		ELSE
		BEGIN
			INSERT INTO SwayamsevakOtherDaayitva (PraantID, SwayamsevakID, SanghaPreritSansthaaID, SocialOrganizationName, Designation, Remark,
				StartYear, EndYear, IsCurrent, AreaOfOperationIDs, MainAreaOfOperationID, ModifiedBy)
			VALUES(@iPraantID, @iSwayamsevakID, @iSanghaPreritSansthaaID, @iSocialOrganizationName, @iOtherDesignation, @iOtherRemark,
				@iStartYear, @iEndYear, @iIsCurrent, @iAreaOfOperationIDs, @iMainAreaOfOperationID, @iModifiedBy)
		END
	END
	ELSE
	BEGIN
		SET @iiDaayitvaID=(SELECT SwayamsevakDaayitvaID FROM SwayamsevakDaayitva WITH(NOLOCK) 
			WHERE SwayamsevakID=@iSwayamsevakID AND IsActive=1 AND LevelID=@iLevelID AND DaayitvaID=@iDaayitvaID AND
			DaayitvaGeoUnitID=@iDaayitvaGeoUnitID);
		IF @iiDaayitvaID IS NOT NULL 
		BEGIN
			UPDATE SwayamsevakDaayitva SET
				StartYear=@iStartYear
				,EndYear=@iEndYear
				,IsCurrent=@iIsCurrent
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE SwayamsevakDaayitvaID=@iiDaayitvaID;
		END
		ELSE
		BEGIN
			UPDATE SwayamsevakDaayitva SET 
				IsCurrent=0
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE SwayamsevakID=@iSwayamsevakID AND IsCurrent=1 AND IsActive=1;
			INSERT INTO SwayamsevakDaayitva(PraantID, SwayamsevakID, DaayitvaID, LevelID,DaayitvaGeoUnitID, GatividhiID,AayaamID,
				StartYear, EndYear, IsCurrent, ModifiedBy) 
			VALUES (@iPraantID, @iSwayamsevakID, @iDaayitvaID, @iLevelID, @iDaayitvaGeoUnitID, @iGatividhiID, @iAayaamID,
				@iStartYear, @iEndYear, @iIsCurrent, @iModifiedBy);
		END
					
	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting GeoUnits For APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoUnitsForApp]
	@iAppUserID INT=NULL
	,@iLevelID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iDaayitvaGeoUnitID INT, @iDaayitvaLevelID INT, @iLevelVasti INT, @iLevelGraam INT, @iLevelMandal INT, @iLevelShahar INT, @iLevelNagar INT, @iLevelBhaag INT;
    DECLARE @iLevelVibhaag INT, @iLevelMahaanagar INT, @iLevelPraant INT, @iLevelKshetra INT, @iPraantID INT, @iLevelUpaNagar INT, @iLevelAkhilBhaaratiya INT;

	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @iLevelVasti=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Vasti');
	SET @iLevelGraam=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Graam');
	SET @iLevelMandal=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Mandal');
	SET @iLevelShahar=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Shahar');
	SET @iLevelNagar=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Nagar');	
	SET @iLevelBhaag=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Bhaag');
	SET @iLevelVibhaag=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Vibhaag');
	SET @iLevelMahaanagar=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Mahaanagar');
	SET @iLevelPraant=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Praant');
	SET @iLevelKshetra=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Kshetra');
	SET @iLevelUpaNagar=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='UpaNagar');	
	SET @iLevelAkhilBhaaratiya=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='AkhilBhaaratiya');	

	SELECT @iDaayitvaLevelID=LevelID, @iDaayitvaGeoUnitID=DaayitvaGeoUnitID FROM SwayamsevakDaayitva WITH(NOLOCK) WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
		AND IsActive=1 AND IsCurrent=1;

	SELECT GeoUnitMaster.GeoUnitID 
		,GeoUnitMaster.GeoUnitName
		,GeoUnitMaster.PraantID
		,GeoUnitMaster.LevelID
		,LevelMaster.LevelName
		,GeoUnitMaster.DisplaySequence
		,GeoUnitMaster.ParentKshetraID
		,GeoUnitMaster.ParentPraantID
		,GeoUnitMaster.ParentMahaanagarID
		,GeoUnitMaster.ParentVibhaagID
		,GeoUnitMaster.ParentBhaagID
		,GeoUnitMaster.ParentNagarID
		,GeoUnitMaster.ParentShaharID
		,GeoUnitMaster.ParentMandalID
		,GeoUnitMaster.ParentGraamID
		,GeoUnitMaster.ParentVastiID
		,GeoUnitMaster.HasGraaminKshetra

		,GeoUnitMaster.ParentAkhilBhaaratiyaID
		,GeoUnitMaster.ParentUpaNagarID
	FROM GeoUnitMaster WITH(NOLOCK) 
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=GeoUnitMaster.LevelID
    LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster MyDaayitvaGeoUnit WITH(NOLOCK) ON MyDaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	WHERE GeoUnitMaster.LevelID=@iLevelID
		AND ((@iDaayitvaLevelID=@iLevelKshetra AND GeoUnitMaster.ParentKshetraID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelPraant AND GeoUnitMaster.ParentPraantID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelMahaanagar AND GeoUnitMaster.ParentMahaanagarID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelVibhaag AND GeoUnitMaster.ParentVibhaagID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelBhaag AND GeoUnitMaster.ParentBhaagID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelNagar AND GeoUnitMaster.ParentNagarID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelShahar AND GeoUnitMaster.ParentShaharID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelMandal AND GeoUnitMaster.ParentMandalID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelGraam AND GeoUnitMaster.ParentGraamID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelVasti AND GeoUnitMaster.ParentVastiID=@iDaayitvaGeoUnitID) OR 
			(@iDaayitvaLevelID=@iLevelUpaNagar AND GeoUnitMaster.ParentUpaNagarID=@iDaayitvaGeoUnitID) OR
			(@iDaayitvaLevelID=@iLevelAkhilBhaaratiya AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iDaayitvaGeoUnitID) OR

            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentKshetraID OR
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentPraantID OR
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentMahaanagarID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentVibhaagID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentBhaagID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentNagarID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentShaharID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentMandalID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentGraamID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentVastiID OR
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentUpaNagarID OR 
            GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentAkhilBhaaratiyaID OR 

		GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.GeoUnitID
            )
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting GeoUnits For APP GRID
-- ======================================================
ALTER PROCEDURE [dbo].[spGetShaakhaasForAppGrid]
	@iAppUserID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iFrequencyID INT=NULL
	,@iVayogatID INT=NULL
	,@iShaakhaaName NVARCHAR(50)=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iShaakhaaLevelID INT, @iMyDaayitvaGeoUnitID INT, @iKaaryavaahDaayitvaID INT, @iSahaKaaryavaahDaayitvaID INT;
	DECLARE @iDaayitvaForIDSangha INT;
	DECLARE @iMyDaayitvaLevelName NVARCHAR(50);

	DECLARE @PrefLangID INT, @Marathi INT, @Hindi INT

	CREATE TABLE #weekDays(WDNumber INT, WDName NVARCHAR(10), WDNameMarathi NVARCHAR(10), WDNameHindi NVARCHAR(10))
	INSERT INTO #weekDays (WDNumber, WDName, WDNameMarathi, WDNameHindi) VALUES
	(0,'Sun',N'रवि',N'रवि'),(1,'Mon',N'सोम',N'सोम'),(2,'Tue',N'मंगळ',N'मंगल'),(3,'Wed',N'बुध',N'बुध'),(4,'Thur',N'गुरु',N'गुरु'),(5,'Fri',N'शुक्र',N'शुक्र'),(6,'Sat',N'शनि',N'शनि')

	SELECT @iPraantID=PraantID, @PrefLangID=PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID;
	SET @iShaakhaaLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Shaakhaa');
	SET @iDaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' AND Code='Sangha');
	SET @iKaaryavaahDaayitvaID=(SELECT DaayitvaID FROM DaayitvaMaster WITH(NOLOCK) WHERE DaayitvaForID=@iDaayitvaForIDSangha AND DaayitvaName='Kaaryvaah');
	SET @iSahaKaaryavaahDaayitvaID=(SELECT DaayitvaID FROM DaayitvaMaster WITH(NOLOCK) WHERE DaayitvaForID=@iDaayitvaForIDSangha AND DaayitvaName='Saha-Kaaryvaah');

	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	IF ISNULL(@iGeoUnitID,0)=0 
	BEGIN
		SET @iMyDaayitvaLevelName=(SELECT LevelName FROM SwayamsevakDaayitva WITH(NOLOCK) 
			INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
			WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1);
		SET @iMyDaayitvaGeoUnitID=(SELECT DaayitvaGeoUnitID FROM SwayamsevakDaayitva WITH(NOLOCK) WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
			AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1);
	END
	ELSE
	BEGIN
		SET @iMyDaayitvaLevelName=(SELECT LevelName FROM GeoUnitMaster WITH(NOLOCK) 
			INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=GeoUnitMaster.LevelID
			WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
		SET @iMyDaayitvaGeoUnitID=@iGeoUnitID;
	END

	SELECT ShaakhaaMaster.ShaakhaaID 
		,ShaakhaaMaster.PraantID
		,ShaakhaaMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName
		,ShaakhaaMaster.FrequencyID
		,ShaakhaaFrequency.CodeForDisplay AS FrequencyCode
		,ShaakhaaMaster.DaysOfWeek
		,ShaakhaaMaster.DayOfMonth
		,ShaakhaaMaster.VayogatID
		,ShaakhaaVayogat.CodeForDisplay AS VayogatCode
		,ShaakhaaMaster.Location
		,ShaakhaaMaster.StartTimeStr
		,ShaakhaaMaster.EndTimeStr
		,ShaakhaaMaster.Remark
		,ShaakhaaMaster.IsSankalpit
		,ShaakhaaMaster.SankalpAadhaar
		,ShaakhaaMaster.SankalpAadhaarSwayamsevakID
		,SWSankalpAadhaar.FullName AS SankalpAadhaarSwayamsevakName
		,ShaakhaaMaster.SankalpAadhaarShaakhaaID
		,SHSankalpAadhaarGeo.GeoUnitName AS SankalpAadhaarShaakhaaName
		,ShaakhaaMaster.SankalpCompletionMonth
		,ShaakhaaMaster.SankalpCompletionYear
		,ShaakhaaMaster.HasToli
		,ShaakhaaMaster.HasPaalak
		,ShaakhaaMaster.OtherOptionalVishay
		,ShaakhaaMaster.OptionalShaaririkVishayID
		,OptionalShaaririkVishay.CodeForDisplay AS OptionalShaaririkVishayCode
		,ShaakhaaMaster.ShaakhaaLatitude
		,ShaakhaaMaster.ShaakhaaLongitude
		,SWKaaryavaah.FullName AS KaaryavaahName
		,SWKaaryavaah.MobileNumber AS KaaryavaahMobileNumber
		,SWSahaKaaryavaah.FullName AS SahaKaaryavaahName
		,SWSahaKaaryavaah.MobileNumber AS SahaKaaryavaahMobileNumber
		,STUFF((SELECT ',' + (CASE WHEN @PrefLangID=@Marathi THEN #weekDays.WDNameMarathi
				WHEN @PrefLangID=@Hindi THEN #weekDays.WDNameHindi
				ELSE #weekDays.WDName END)
			FROM dbo.Split(ShaakhaaMaster.DaysOfWeek,',') X
			INNER JOIN #weekDays ON #weekDays.WDNumber=X.items
			ORDER BY #weekDays.WDNumber FOR XML PATH('')), 1, 1, '') AS DayNamesOfWeek

	FROM GeoUnitMaster WITH(NOLOCK) 
	INNER JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.GeoUnitID=GeoUnitMaster.GeoUnitID
	LEFT JOIN StaticMaster OptionalShaaririkVishay WITH(NOLOCK) ON OptionalShaaririkVishay.EntityType='ShaaririkVishay'
		AND OptionalShaaririkVishay.StaticID=ShaakhaaMaster.OptionalShaaririkVishayID AND OptionalShaaririkVishay.IsActive=1
	LEFT JOIN StaticMaster ShaakhaaFrequency WITH(NOLOCK) ON ShaakhaaFrequency.EntityType='ShaakhaaFrequency'
		AND ShaakhaaFrequency.StaticID=ShaakhaaMaster.FrequencyID AND ShaakhaaFrequency.IsActive=1
	LEFT JOIN StaticMaster ShaakhaaVayogat WITH(NOLOCK) ON ShaakhaaVayogat.EntityType='ShaakhaaVayogat'
		AND ShaakhaaVayogat.StaticID=ShaakhaaMaster.VayogatID AND ShaakhaaVayogat.IsActive=1
	LEFT JOIN SwayamsevakDaayitva KaaryavaahDaayitva WITH(NOLOCK) ON KaaryavaahDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.GeoUnitID 
		AND KaaryavaahDaayitva.DaayitvaID=@iKaaryavaahDaayitvaID
	LEFT JOIN SwayamsevakDaayitva SahaKaaryavaahDaayitva WITH(NOLOCK) ON SahaKaaryavaahDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.GeoUnitID 
		AND SahaKaaryavaahDaayitva.DaayitvaID=@iSahaKaaryavaahDaayitvaID
	LEFT JOIN SwayamsevakMaster SWKaaryavaah WITH(NOLOCK) ON SWKaaryavaah.SwayamsevakID=KaaryavaahDaayitva.SwayamsevakID
	LEFT JOIN SwayamsevakMaster SWSahaKaaryavaah WITH(NOLOCK) ON SWSahaKaaryavaah.SwayamsevakID=SahaKaaryavaahDaayitva.SwayamsevakID
	LEFT JOIN SwayamsevakMaster SWSankalpAadhaar WITH(NOLOCK) ON SWSankalpAadhaar.SwayamsevakID=ShaakhaaMaster.SankalpAadhaarSwayamsevakID
	LEFT JOIN ShaakhaaMaster SHSankalpAadhaar WITH(NOLOCK) ON SHSankalpAadhaar.ShaakhaaID=ShaakhaaMaster.SankalpAadhaarShaakhaaID
	LEFT JOIN GeoUnitMaster SHSankalpAadhaarGeo WITH(NOLOCK) ON SHSankalpAadhaarGeo.GeoUnitID=SHSankalpAadhaar.GeoUnitID
	WHERE GeoUnitMaster.LevelID=@iShaakhaaLevelID
		AND (ShaakhaaMaster.FrequencyID=@iFrequencyID OR @iFrequencyID IS NULL)
		AND (ShaakhaaMaster.VayogatID=@iVayogatID OR @iVayogatID IS NULL)
		AND (GeoUnitMaster.GeoUnitName LIKE CONCAT('%', @iShaakhaaName, '%') OR ISNULL(@iShaakhaaName,'')='')

		AND ((@iMyDaayitvaLevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@iMyDaayitvaGeoUnitID) 
			OR (@iMyDaayitvaLevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Graam' AND GeoUnitMaster.ParentGraamID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@iMyDaayitvaGeoUnitID)

			OR (@iMyDaayitvaLevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iMyDaayitvaGeoUnitID)
			OR (@iMyDaayitvaLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iMyDaayitvaGeoUnitID)

			OR GeoUnitMaster.GeoUnitID=@iMyDaayitvaGeoUnitID) ;

	DROP TABLE #weekDays
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting GeoUnits For Details for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetShaakhaaDetailsForApp]
	@iShaakhaaID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @iKaaryavaahDaayitvaID INT, @iSahaKaaryavaahDaayitvaID INT, @iDaayitvaForIDSangha INT;

	SET @iPraantID=(SELECT PraantID FROM ShaakhaaMaster WITH(NOLOCK) WHERE ShaakhaaID=@iShaakhaaID);
	SET @iDaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' AND Code='Sangha');
	SET @iKaaryavaahDaayitvaID=(SELECT DaayitvaID FROM DaayitvaMaster WITH(NOLOCK) WHERE DaayitvaForID=@iDaayitvaForIDSangha AND DaayitvaName='Kaaryvaah');
	SET @iSahaKaaryavaahDaayitvaID=(SELECT DaayitvaID FROM DaayitvaMaster WITH(NOLOCK) WHERE DaayitvaForID=@iDaayitvaForIDSangha AND DaayitvaName='Saha-Kaaryvaah');

	SELECT ShaakhaaMaster.ShaakhaaID 
		,ShaakhaaMaster.PraantID
		,ShaakhaaMaster.GeoUnitID
		,ShaakhaaGeoUnit.GeoUnitName
		,ShaakhaaGeoUnit.GeoUnitNameDevNaagari
		,ShaakhaaGeoUnit.GeoUnitNameMarathi
		,ShaakhaaGeoUnit.GeoUnitNameHindi
		,ShaakhaaMaster.FrequencyID
		,ShaakhaaFrequency.CodeForDisplay AS FrequencyCode
		,ShaakhaaMaster.DaysOfWeek
		,ShaakhaaMaster.DayOfMonth
		,ShaakhaaMaster.VayogatID
		,ShaakhaaVayogat.CodeForDisplay AS VayogatCode
		,ShaakhaaMaster.Location
		,ShaakhaaMaster.StartTimeStr
		,ShaakhaaMaster.EndTimeStr
		,ShaakhaaMaster.Remark
		,ShaakhaaMaster.IsSankalpit
		,ShaakhaaMaster.SankalpAadhaar
		,ShaakhaaMaster.SankalpAadhaarSwayamsevakID
		,SWSankalpAadhaar.FullName AS SankalpAadhaarSwayamsevakName
		,ShaakhaaMaster.SankalpAadhaarShaakhaaID
		,SHSankalpAadhaarGeo.GeoUnitName AS SankalpAadhaarShaakhaaName
		,ShaakhaaMaster.SankalpCompletionMonth
		,ShaakhaaMaster.SankalpCompletionYear
		,ShaakhaaMaster.HasToli
		,ShaakhaaMaster.HasPaalak
		,ShaakhaaMaster.OtherOptionalVishay
		,ShaakhaaMaster.OptionalShaaririkVishayID
		,OptionalShaaririkVishay.CodeForDisplay AS OptionalShaaririkVishayCode
		,ShaakhaaMaster.ShaakhaaLatitude
		,ShaakhaaMaster.ShaakhaaLongitude
		,ShaakhaaGeoUnit.ParentBhaagID
		,ShaakhaaGeoUnit.ParentNagarID
		,ShaakhaaGeoUnit.ParentUpaNagarID
		,ShaakhaaGeoUnit.ParentShaharID
		,ShaakhaaGeoUnit.ParentMandalID
		,ShaakhaaGeoUnit.ParentGraamID
		,ShaakhaaGeoUnit.ParentVastiID
		,SWKaaryavaah.FullName AS KaaryavaahName
		,SWKaaryavaah.MobileNumber AS KaaryavaahMobileNumber
		,SWSahaKaaryavaah.FullName AS SahaKaaryavaahName
		,SWSahaKaaryavaah.MobileNumber AS SahaKaaryavaahMobileNumber
	FROM ShaakhaaMaster WITH(NOLOCK) 
	INNER JOIN GeoUnitMaster ShaakhaaGeoUnit WITH(NOLOCK) ON ShaakhaaGeoUnit.GeoUnitID=ShaakhaaMaster.GeoUnitID
	LEFT JOIN StaticMaster ShaakhaaFrequency WITH(NOLOCK) ON ShaakhaaFrequency.EntityType='ShaakhaaFrequency'
		AND ShaakhaaFrequency.StaticID=ShaakhaaMaster.FrequencyID AND ShaakhaaFrequency.IsActive=1
	LEFT JOIN StaticMaster ShaakhaaVayogat WITH(NOLOCK) ON ShaakhaaVayogat.EntityType='ShaakhaaVayogat'
		AND ShaakhaaVayogat.StaticID=ShaakhaaMaster.VayogatID AND ShaakhaaVayogat.IsActive=1
	LEFT JOIN StaticMaster OptionalShaaririkVishay WITH(NOLOCK) ON OptionalShaaririkVishay.EntityType='ShaaririkVishay'
		AND OptionalShaaririkVishay.StaticID=ShaakhaaMaster.OptionalShaaririkVishayID AND OptionalShaaririkVishay.IsActive=1       
	LEFT JOIN SwayamsevakDaayitva KaaryavaahDaayitva WITH(NOLOCK) ON KaaryavaahDaayitva.DaayitvaGeoUnitID=ShaakhaaMaster.GeoUnitID 
		AND KaaryavaahDaayitva.DaayitvaID=@iKaaryavaahDaayitvaID
	LEFT JOIN SwayamsevakDaayitva SahaKaaryavaahDaayitva WITH(NOLOCK) ON SahaKaaryavaahDaayitva.DaayitvaGeoUnitID=ShaakhaaMaster.GeoUnitID 
		AND SahaKaaryavaahDaayitva.DaayitvaID=@iSahaKaaryavaahDaayitvaID
	LEFT JOIN SwayamsevakMaster SWKaaryavaah WITH(NOLOCK) ON SWKaaryavaah.SwayamsevakID=KaaryavaahDaayitva.SwayamsevakID
	LEFT JOIN SwayamsevakMaster SWSahaKaaryavaah WITH(NOLOCK) ON SWSahaKaaryavaah.SwayamsevakID=SahaKaaryavaahDaayitva.SwayamsevakID
	LEFT JOIN SwayamsevakMaster SWSankalpAadhaar WITH(NOLOCK) ON SWSankalpAadhaar.SwayamsevakID=ShaakhaaMaster.SankalpAadhaarSwayamsevakID
	LEFT JOIN ShaakhaaMaster SHSankalpAadhaar WITH(NOLOCK) ON SHSankalpAadhaar.ShaakhaaID=ShaakhaaMaster.SankalpAadhaarShaakhaaID
	LEFT JOIN GeoUnitMaster SHSankalpAadhaarGeo WITH(NOLOCK) ON SHSankalpAadhaarGeo.GeoUnitID=SHSankalpAadhaar.GeoUnitID
	WHERE ShaakhaaMaster.ShaakhaaID=@iShaakhaaID
		AND ShaakhaaMaster.IsActive=1 ;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Shaakhaa Vrutta List For APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetShaakhaaVruttaListForApp]
	@iShaakhaaID INT = NULL
	,@iShaakhaaVruttaID INT = NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	SELECT ShaakhaaVrutta.ShaakhaaVruttaID 
		,ShaakhaaVrutta.PraantID
		,ShaakhaaVrutta.ShaakhaaID
		,ShaakhaaGeoUnit.GeoUnitName AS ShaakhaaName
		,ShaakhaaGeoUnit.GeoUnitNameDevNaagari
		,ShaakhaaGeoUnit.GeoUnitNameMarathi
		,ShaakhaaGeoUnit.GeoUnitNameHindi
		,ShaakhaaVrutta.VruttaDate
		,ShaakhaaVrutta.ShishuCount
		,ShaakhaaVrutta.BaalVidyaarthiCount
		,ShaakhaaVrutta.TarunVidyaarthiCount
		,ShaakhaaVrutta.TarunVyavasaayeeCount
		,ShaakhaaVrutta.ProudhaVyavasaayeeCount
		,ShaakhaaVrutta.AbhyaagatCount
		,ShaakhaaVrutta.IsDoneDeepBreathing
		,ShaakhaaVrutta.IsDoneDandaPrahaar
		,ShaakhaaVrutta.IsDoneSooryaNamaskaar
		,ShaakhaaVrutta.IsDoneSanchalanAbhyaas
		,ShaakhaaVrutta.IsDoneSaanghikGeet
		,ShaakhaaVrutta.IsDoneAmrutaVachan
		,ShaakhaaVrutta.IsDoneSubhaashit
		,ShaakhaaVrutta.IsOptionalShaaririk
		,ShaakhaaVrutta.IsOptionalOther
		,ShaakhaaVrutta.Remark
	FROM ShaakhaaVrutta WITH(NOLOCK)
	INNER JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.ShaakhaaID=ShaakhaaVrutta.ShaakhaaID
	INNER JOIN GeoUnitMaster ShaakhaaGeoUnit WITH(NOLOCK) ON ShaakhaaGeoUnit.GeoUnitID=ShaakhaaMaster.GeoUnitID
	WHERE (ShaakhaaVrutta.ShaakhaaID=@iShaakhaaID OR @iShaakhaaID IS NULL)
		AND (ShaakhaaVrutta.ShaakhaaVruttaID=@iShaakhaaVruttaID OR @iShaakhaaVruttaID IS NULL)
		AND ShaakhaaVrutta.IsActive=1 
		AND ShaakhaaVrutta.VruttaDate>=DATEADD(dd,-60,GETDATE())
	ORDER BY ShaakhaaVrutta.VruttaDate;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Shaakhaa Vrutta
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveShaakhaaVruttaForApp]
	@iShaakhaaVruttaID INT =NULL
	,@iPraantID INT=NULL
	,@iShaakhaaID INT =NULL
	,@iVruttaDateStr NVARCHAR(10)=NULL
	,@iShishuCount INT=NULL
	,@iBaalVidyaarthiCount INT=NULL
	,@iTarunVidyaarthiCount INT=NULL
	,@iTarunVyavasaayeeCount INT=NULL
	,@iProudhaVyavasaayeeCount INT=NULL
	,@iAbhyaagatCount INT=NULL
	,@iIsDoneDeepBreathing BIT=NULL
	,@iIsDoneDandaPrahaar BIT=NULL
	,@iIsDoneSooryaNamaskaar BIT=NULL
	,@iIsDoneSanchalanAbhyaas BIT=NULL
	,@iIsDoneSaanghikGeet BIT=NULL
	,@iIsDoneAmrutaVachan BIT=NULL
	,@iIsDoneSubhaashit BIT=NULL
	,@iIsOptionalShaaririk BIT=NULL
	,@iIsOptionalOther BIT=NULL
	,@iRemark NVARCHAR(200)=NULL
	,@iModifiedBy INT=NULL
	,@oShaakhaaVruttaID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
	DECLARE @iiVruttaDate DATE;
	SET @iiVruttaDate=CONVERT(DATE,CONCAT(SUBSTRING(@iVruttaDateStr,7,4), '-', SUBSTRING(@iVruttaDateStr,4,2), '-', SUBSTRING(@iVruttaDateStr,1,2)));

	IF EXISTS(SELECT 1 FROM ShaakhaaVrutta WITH(NOLOCK) WHERE ShaakhaaID=@iShaakhaaID 
		AND VruttaDate=@iiVruttaDate)
		SET @iShaakhaaVruttaID=(SELECT ShaakhaaVruttaID FROM ShaakhaaVrutta 
			WITH(NOLOCK) WHERE ShaakhaaID=@iShaakhaaID AND VruttaDate=@iiVruttaDate);

	SET @oShaakhaaVruttaID=@iShaakhaaVruttaID;

	IF @iShaakhaaVruttaID!=0 
	BEGIN
		UPDATE ShaakhaaVrutta SET
			ShishuCount=ISNULL(@iShishuCount,0)
			,BaalVidyaarthiCount=ISNULL(@iBaalVidyaarthiCount,0)
			,TarunVidyaarthiCount=ISNULL(@iTarunVidyaarthiCount,0)
			,TarunVyavasaayeeCount=ISNULL(@iTarunVyavasaayeeCount,0)
			,ProudhaVyavasaayeeCount=ISNULL(@iProudhaVyavasaayeeCount,0)
			,AbhyaagatCount=ISNULL(@iAbhyaagatCount,0)
			,IsDoneDeepBreathing=@iIsDoneDeepBreathing
			,IsDoneDandaPrahaar=@iIsDoneDandaPrahaar
			,IsDoneSooryaNamaskaar=@iIsDoneSooryaNamaskaar
			,IsDoneSanchalanAbhyaas=@iIsDoneSanchalanAbhyaas
			,IsDoneSaanghikGeet=@iIsDoneSaanghikGeet
			,IsDoneAmrutaVachan=@iIsDoneAmrutaVachan
			,IsDoneSubhaashit=@iIsDoneSubhaashit
			,IsOptionalShaaririk=@iIsOptionalShaaririk
			,IsOptionalOther=@iIsOptionalOther
			,Remark=@iRemark
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE ShaakhaaVruttaID=@iShaakhaaVruttaID;
	END
	ELSE
	BEGIN
		INSERT INTO ShaakhaaVrutta(PraantID
			,ShaakhaaID
			,VruttaDate
			,ShishuCount
			,BaalVidyaarthiCount
			,TarunVidyaarthiCount
			,TarunVyavasaayeeCount
			,ProudhaVyavasaayeeCount
			,AbhyaagatCount
			,IsDoneDeepBreathing
			,IsDoneDandaPrahaar
			,IsDoneSooryaNamaskaar
			,IsDoneSanchalanAbhyaas
			,IsDoneSaanghikGeet
			,IsDoneAmrutaVachan
			,IsDoneSubhaashit
			,IsOptionalShaaririk
			,IsOptionalOther
			,Remark
			,ModifiedBy) 
		VALUES (@iPraantID
			,@iShaakhaaID
			,@iiVruttaDate
			,ISNULL(@iShishuCount,0)
			,ISNULL(@iBaalVidyaarthiCount,0)
			,ISNULL(@iTarunVidyaarthiCount,0)
			,ISNULL(@iTarunVyavasaayeeCount,0)
			,ISNULL(@iProudhaVyavasaayeeCount,0)
			,ISNULL(@iAbhyaagatCount,0)
			,@iIsDoneDeepBreathing
			,@iIsDoneDandaPrahaar
			,@iIsDoneSooryaNamaskaar
			,@iIsDoneSanchalanAbhyaas
			,@iIsDoneSaanghikGeet
			,@iIsDoneAmrutaVachan
			,@iIsDoneSubhaashit
			,@iIsOptionalShaaririk
			,@iIsOptionalOther
			,@iRemark
			,@iModifiedBy);
        
		SET @oShaakhaaVruttaID=SCOPE_IDENTITY();

	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Deleting Shaakhaa Vrutta
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteShaakhaaVruttaForApp]
	@iShaakhaaVruttaID INT =NULL
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		DELETE FROM ShaakhaaVrutta WHERE ShaakhaaVruttaID=@iShaakhaaVruttaID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Deleting Shaakhaa
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteShaakhaaForApp]
	@iShaakhaaID INT =NULL
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		DELETE FROM ShaakhaaVrutta WHERE ShaakhaaID=@iShaakhaaID;
		DELETE FROM ShaakhaaMaster WHERE ShaakhaaID=@iShaakhaaID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Shaakhaa Sewa Vasti Links for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetShaakhaaSewaVastiLinksForApp]
	@iShaakhaaID INT = NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	DECLARE @bhaagID INT, @nagarID INT;

	SELECT @bhaagID=ParentBhaagID, @nagarID=ParentNagarID FROM GeoUnitMaster WITH(NOLOCK)
	INNER JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.GeoUnitID=GeoUnitMaster.GeoUnitID
	WHERE ShaakhaaMaster.ShaakhaaID=@iShaakhaaID;

	SELECT ShaakhaaSewaVastiLink.ShaakhaaSewaVastiLinkID
		,ShaakhaaSewaVastiLink.PraantID
		,ShaakhaaSewaVastiLink.ShaakhaaID
		,GeoUnitMaster.GeoUnitName AS ShaakhaaName
		,GeoUnitMaster.GeoUnitNameDevNaagari AS ShaakhaaNameDevNaagari
		,SewaVastiMaster.SewaVastiID
		,SewaVastiMaster.SewaVastiName
		,ShaakhaaSewaVastiLink.IsLinked
	FROM SewaVastiMaster WITH(NOLOCK)
	LEFT JOIN ShaakhaaSewaVastiLink WITH(NOLOCK) ON ShaakhaaSewaVastiLink.SewaVastiID=SewaVastiMaster.SewaVastiID
	LEFT JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.ShaakhaaID=ShaakhaaSewaVastiLink.ShaakhaaID
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=ShaakhaaMaster.GeoUnitID
	WHERE SewaVastiMaster.BhaagID=@bhaagID;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Shaakhaa Sew Vasti Link
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveShaakhaaSewaVastiLinkForApp]
	@iPraantID INT =NULL
	,@iShaakhaaID INT  =NULL
	,@iSewaVastiID INT =NULL
	,@iIsLinked BIT =NULL
	,@iModifiedBy INT =NULL
	,@oShaakhaaID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		SET @oShaakhaaID=@iShaakhaaID;

	IF ISNULL(@iIsLinked,0)=0 
	BEGIN
		DELETE FROM ShaakhaaSewaVastiLink WHERE ShaakhaaID=@iShaakhaaID AND SewaVastiID=@iSewaVastiID;
	END
	ELSE
	BEGIN
		IF NOT EXISTS(SELECT 1 FROM ShaakhaaSewaVastiLink WITH(NOLOCK) WHERE ShaakhaaID=@iShaakhaaID 
			AND SewaVastiID=@iSewaVastiID) 
		BEGIN
			INSERT INTO ShaakhaaSewaVastiLink(PraantID
				,ShaakhaaID
				,SewaVastiID
				,IsLinked
				,ModifiedBy) 
			VALUES (@iPraantID
				,@iShaakhaaID
				,@iSewaVastiID
				,@iIsLinked
				,@iModifiedBy);
		END 
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 07-12-2021
-- Description:	Getting Shaakhaa Toli Sadasya for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetShaakhaaToliSadasyaForApp]
	@iShaakhaaID INT
AS
BEGIN
	
	SET NOCOUNT ON;

--	DECLARE @iShaakhaaID INT=2
	SELECT SwayamsevakDaayitva.SwayamsevakID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,DaayitvaMaster.DaayitvaName
		,SwayamsevakDaayitva.StartYear
	FROM SwayamsevakDaayitva WITH(NOLOCK)
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=SwayamsevakDaayitva.SwayamsevakID
	INNER JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
	INNER JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	WHERE ShaakhaaMaster.ShaakhaaID=@iShaakhaaID AND SwayamsevakDaayitva.IsCurrent=1 
		AND SwayamsevakDaayitva.IsActive=1
	ORDER BY DaayitvaMaster.DaayitvaName;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Shaakhaa Pat for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetShaakhaaPatForApp]
	@iShaakhaaID INT = NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	SELECT DISTINCT SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakMaster.LinkedGeoUnitID
		,LinkedGeo.GeoUnitName AS LinkedGeoUnitName
		,SwayamsevakMaster.PreferredLanguageID
		,PrefLanguage.Code AS PreferredLanguageCode
		,SwayamsevakMaster.CanUseApp
	FROM ShaakhaaMaster WITH(NOLOCK)
	LEFT JOIN SwayamsevakMaster WITH(NOLOCK)ON SwayamsevakMaster.LinkedShaakhaaID=ShaakhaaMaster.GeoUnitID
	LEFT JOIN GeoUnitMaster LinkedGeo WITH(NOLOCK)ON LinkedGeo.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK)ON PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
	WHERE ShaakhaaMaster.ShaakhaaID=@iShaakhaaID;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Shaakhaa Co ordinates
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveShaakhaaCoordinatesForApp]
	@iPraantID INT =NULL
	,@iShaakhaaID INT  =NULL
	,@iShaakhaaLatitude DECIMAL(11,6)=NULL 
	,@iShaakhaaLongitude DECIMAL(11,6)=NULL 
	,@iModifiedBy INT =NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		UPDATE ShaakhaaMaster 
		SET
			ShaakhaaLatitude=@iShaakhaaLatitude
			,ShaakhaaLongitude=@iShaakhaaLongitude
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE ShaakhaaID=@iShaakhaaID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Shaakhaa Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveShaakhaaAppData]
	@iPraantID INT=NULL
	,@iParentBhaagID INT =NULL
	,@iParentNagarID INT=NULL
	,@iParentShaharID INT=NULL
	,@iParentMandalID INT=NULL
	,@iParentGraamID INT=NULL
	,@iParentVastiID INT=NULL
	,@iShaakhaaID INT =NULL
	,@iShaakhaaName NVARCHAR(50)=NULL
	,@iShaakhaaNameDevNaagari NVARCHAR(50)=NULL
	,@iFrequencyID INT=NULL
	,@iDaysOfWeek NVARCHAR(20)=NULL
	,@iDayOfMonth NVARCHAR(50)=NULL
	,@iVayogatID INT =NULL
	,@iLocation NVARCHAR(50)=NULL
	,@iStartTimeStr NVARCHAR(10)=NULL
	,@iEndTimeStr NVARCHAR(10)=NULL
	,@iRemark NVARCHAR(50)=NULL
	,@iIsSankalpit BIT=NULL
	,@iSankalpAadhaar NVARCHAR(20)=NULL
	,@iSankalpAadhaarSwayamsevakID INT=NULL
	,@iSankalpAadhaarShaakhaaID INT=NULL
	,@iSankalpCompletionMonth INT=NULL
	,@iSankalpCompletionYear INT=NULL
	,@iHasToli BIT=NULL
	,@iHasPaalak BIT=NULL
	,@iOtherOptionalVishay NVARCHAR(100)=NULL
	,@iOptionalShaaririkVishayID INT=NULL
	,@iModifiedBy INT=NULL
	,@oShaakhaaID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		DECLARE @iDuplicate BIT;
		DECLARE @iParentGeoUnitName NVARCHAR(50);
		DECLARE @iGeoUnitID INT, @iParentGeoUnitID INT, @iShaakhaaLevelID INT, @iNewGeoUnitID INT, @iDisplaySequence INT;

		SET @iDuplicate=0;
		SET @iShaakhaaLevelID=(SELECT LevelID FROM LevelMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND LevelName='Shaakhaa');

		SET @iParentGeoUnitID=ISNULL(@iParentVastiID,@iParentGraamID);
		SET @iParentGeoUnitName=(SELECT GeoUnitName FROM GeoUnitMaster WITH(NOLOCK) WHERE GeoUnitID=@iParentGeoUnitID);
		SET @iGeoUnitID=(SELECT GeoUnitID FROM ShaakhaaMaster WITH(NOLOCK) WHERE ShaakhaaID=@iShaakhaaID);
		SET @iGeoUnitID=ISNULL(@iGeoUnitID,0);

		IF EXISTS(SELECT 1 FROM GeoUnitMaster WITH(NOLOCK) WHERE ParentBhaagID=@iParentBhaagID AND ParentNagarID=@iParentNagarID 
			AND ((@iParentShaharID IS NULL AND ParentShaharID IS NULL) OR (@iParentShaharID IS NOT NULL AND ParentShaharID=@iParentShaharID))
			AND ((@iParentMandalID IS NULL AND ParentMandalID IS NULL) OR (@iParentMandalID IS NOT NULL AND ParentMandalID=@iParentMandalID))
			AND ((@iParentGraamID IS NULL AND ParentGraamID IS NULL) OR (@iParentGraamID IS NOT NULL AND ParentGraamID=@iParentGraamID))
			AND ((@iParentVastiID IS NULL AND ParentVastiID IS NULL) OR (@iParentVastiID IS NOT NULL AND ParentVastiID=@iParentVastiID)) 
			AND GeoUnitName=@iShaakhaaName AND GeoUnitID!=@iGeoUnitID) 
		BEGIN
			SELECT CONCAT('Two or more Shaakhaas with Same Name are Not Allowed under One Parent - ',@iParentGeoUnitName) MSG
			RETURN	
		END

		SET @oShaakhaaID=@iShaakhaaID;
    
		IF @iShaakhaaID!=0 
		BEGIN
			UPDATE ShaakhaaMaster SET
				GeoUnitID=@iGeoUnitID
				,FrequencyID=@iFrequencyID
				,VayogatID=@iVayogatID
				,IsSankalpit=@iIsSankalpit
				,SankalpAadhaar=(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpAadhaar END)
				,SankalpAadhaarSwayamsevakID=(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpAadhaarSwayamsevakID END)
				,SankalpAadhaarShaakhaaID=(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpAadhaarShaakhaaID END)
				,SankalpCompletionMonth=(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpCompletionMonth END)
				,SankalpCompletionYear=(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpCompletionYear END)

				,DaysOfWeek=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iDaysOfWeek END)
				,DayOfMonth=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iDayOfMonth END)
				,Location=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iLocation END)
				,StartTimeStr=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iStartTimeStr END)
				,EndTimeStr=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iEndTimeStr END)
				,Remark=@iRemark
				,HasToli=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iHasToli END)
				,HasPaalak=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iHasPaalak END)
				,OtherOptionalVishay=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iOtherOptionalVishay END)
				,OptionalShaaririkVishayID=(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iOptionalShaaririkVishayID END)
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE ShaakhaaID=@iShaakhaaID;
        
			UPDATE GeoUnitMaster SET
				GeoUnitName=RTRIM(LTRIM(@iShaakhaaName))
				,GeoUnitNameDevNaagari=RTRIM(LTRIM(@iShaakhaaName))
				,GeoUnitNameMarathi=RTRIM(LTRIM(@iShaakhaaName))
				,GeoUnitNameHindi=RTRIM(LTRIM(@iShaakhaaName))
				,ParentBhaagID=@iParentBhaagID
				,ParentShaharID=@iParentShaharID
				,ParentNagarID=@iParentNagarID
				,ParentMandalID=@iParentMandalID
				,ParentGraamID=@iParentGraamID
				,ParentVastiID=@iParentVastiID
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE GeoUnitID=@iGeoUnitID
				--AND (GeoUnitName!=@iShaakhaaName OR GeoUnitNameDevNaagari!=@iShaakhaaNameDevNaagari);

		END
		ELSE
		BEGIN
			SET @iDisplaySequence=0;
			SET @iDisplaySequence=(SELECT MAX(DisplaySequence) FROM GeoUnitMaster WITH(NOLOCK) WHERE 
				((@iParentGraamID IS NOT NULL AND ParentGraamID=@iParentGraamID) OR 
					(@iParentVastiID IS NOT NULL AND ParentVastiID=@iParentVastiID)));
			SET @iDisplaySequence=ISNULL(@iDisplaySequence,0)+1;

			INSERT INTO GeoUnitMaster(PraantID
				,GeoUnitName
				,GeoUnitNameDevNaagari
				,GeoUnitNameMarathi
				,GeoUnitNameHindi
				,LevelID
				,DisplaySequence
				,ParentKshetraID
				,ParentPraantID
				,ParentMahaanagarID
				,ParentVibhaagID
				,ParentBhaagID
				,ParentShaharID
				,ParentNagarID
				,ParentMandalID
				,ParentGraamID
				,ParentVastiID
				,HasGraaminKshetra
				,ModifiedBy) 
			SELECT @iPraantID
				,RTRIM(LTRIM(@iShaakhaaName))
				,RTRIM(LTRIM(@iShaakhaaName))
				,RTRIM(LTRIM(@iShaakhaaName))
				,RTRIM(LTRIM(@iShaakhaaName))
				,@iShaakhaaLevelID
				,@iDisplaySequence
				,GeoUnitMaster.ParentKshetraID
				,GeoUnitMaster.ParentPraantID
				,GeoUnitMaster.ParentMahaanagarID
				,GeoUnitMaster.ParentVibhaagID
				,@iParentBhaagID
				,@iParentShaharID
				,@iParentNagarID
				,@iParentMandalID
				,@iParentGraamID
				,@iParentVastiID
				,GeoUnitMaster.HasGraaminKshetra
				,@iModifiedBy
			FROM GeoUnitMaster WHERE GeoUnitID=@iParentGeoUnitID;
        
			SET @iNewGeoUnitID=SCOPE_IDENTITY();
			SET @iGeoUnitID=@iNewGeoUnitID;

			INSERT INTO ShaakhaaMaster(
				PraantID
				,GeoUnitID
				,FrequencyID
				,DaysOfWeek
				,DayOfMonth
				,VayogatID
				,Location
				,StartTimeStr
				,EndTimeStr
				,Remark
				,IsSankalpit
				,SankalpAadhaar
				,SankalpAadhaarSwayamsevakID
				,SankalpAadhaarShaakhaaID
				,SankalpCompletionMonth
				,SankalpCompletionYear
				,HasToli
				,HasPaalak
				,OtherOptionalVishay
				,OptionalShaaririkVishayID
				,ModifiedBy)
			VALUES(
				@iPraantID
				,@iNewGeoUnitID
				,@iFrequencyID
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iDaysOfWeek END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iDayOfMonth END)
				,@iVayogatID
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iLocation END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iStartTimeStr END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iEndTimeStr END)
				,@iRemark
				,@iIsSankalpit
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpAadhaar END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpAadhaarSwayamsevakID END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpAadhaarShaakhaaID END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpCompletionMonth END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=0 THEN NULL ELSE @iSankalpCompletionYear END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iHasToli END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iHasPaalak END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iOtherOptionalVishay END)
				,(CASE WHEN ISNULL(@iIsSankalpit,0)=1 THEN NULL ELSE @iOptionalShaaririkVishayID END)
				,@iModifiedBy);

			SET @oShaakhaaID=SCOPE_IDENTITY();

		END 

		EXEC spUpdateBhaugolikVistaarByShaakhaa @iGeoUnitID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Soochis for App Grid
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSoochisForAppGrid]
	@iAppUserID INT=NULL
	,@iSearchCriteria NVARCHAR(50)=NULL
	,@iIncludeOwned BIT=NULL
	,@iIncludeShared BIT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT;
	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);

	SELECT SoochiMaster.SoochiID 
		,SoochiMaster.PraantID
		,SoochiMaster.SoochiName
		,SoochiMaster.OwnerSwayamsevakID
		,OwnerSwayamsevak.FullName AS OwnerSwayamsevakFullName
		,SoochiMaster.Remark
		,SoochiMaster.StatusID
		,SoochiStatus.CodeForDisplay AS StatusCode
		,(SELECT COUNT(*) FROM SoochiSharing WITH(NOLOCK) WHERE SoochiSharing.SoochiID=SoochiMaster.SoochiID AND SoochiSharing.IsActive=1) AS SoochiSharingCount
		,(SELECT COUNT(*) FROM SoochiMember WITH(NOLOCK) WHERE SoochiMember.SoochiID=SoochiMaster.SoochiID AND SoochiMember.IsActive=1) AS SoochiMemberCount
		,(CASE WHEN SoochiMaster.OwnerSwayamsevakID=@iAppUserID THEN 1 ELSE 0 END) AS AppUserIsOwner
		,(CASE WHEN SoochiSharing.CanEdit=1 OR SoochiMaster.OwnerSwayamsevakID=@iAppUserID THEN 1 ELSE 0 END) AS AppUserCanEdit
	FROM SoochiMaster WITH(NOLOCK) 
	INNER JOIN SwayamsevakMaster OwnerSwayamsevak WITH(NOLOCK) ON OwnerSwayamsevak.SwayamsevakID=SoochiMaster.OwnerSwayamsevakID
	LEFT JOIN SoochiSharing WITH(NOLOCK) ON SoochiSharing.SoochiID=SoochiMaster.SoochiID AND SoochiSharing.SwayamsevakID=@iAppUserID
	LEFT JOIN StaticMaster SoochiStatus WITH(NOLOCK) ON SoochiStatus.PraantID=@iPraantID AND SoochiStatus.EntityType='SoochiStatus'
		AND SoochiStatus.StaticID=SoochiMaster.StatusID AND SoochiStatus.IsActive=1
	WHERE SoochiMaster.IsActive=1
		AND ((ISNULL(@iIncludeOwned,0)=1 AND SoochiMaster.OwnerSwayamsevakID=@iAppUserID) 
			OR (ISNULL(@iIncludeShared,0)=1 AND EXISTS(SELECT 1 FROM SoochiSharing WITH(NOLOCK) 
				WHERE SoochiSharing.SoochiID=SoochiMaster.SoochiID 
				AND SoochiSharing.SwayamsevakID=@iAppUserID AND SoochiSharing.IsActive=1)))

		AND (SoochiMaster.SoochiName LIKE CONCAT('%', @iSearchCriteria, '%')
			OR OwnerSwayamsevak.FullName LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR OwnerSwayamsevak.MobileNumber LIKE CONCAT('%', @iSearchCriteria, '%') 
			OR ISNULL(@iSearchCriteria,'')='');
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Soochis Details for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSoochiDetailsForApp]
	@iSoochiID INT =NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT;
	SET @iPraantID=(SELECT PraantID FROM SoochiMaster WITH(NOLOCK) WHERE SoochiID=@iSoochiID);

	/* Soochi Master */
	SELECT SoochiMaster.SoochiID 
		,SoochiMaster.PraantID
		,SoochiMaster.SoochiName
		,SoochiMaster.OwnerSwayamsevakID
		,OwnerSwayamsevak.FullName AS OwnerSwayamsevakFullName
		,SoochiMaster.Remark
		,SoochiMaster.StatusID
		,SoochiStatus.CodeForDisplay AS StatusCode
		,(SELECT COUNT(*) FROM SoochiSharing WITH(NOLOCK) WHERE SoochiSharing.SoochiID=SoochiMaster.SoochiID AND IsActive=1) AS SoochiSharingCount
		,(SELECT COUNT(*) FROM SoochiMember WITH(NOLOCK) WHERE SoochiMember.SoochiID=SoochiMaster.SoochiID AND IsActive=1) AS SoochiMemberCount
	FROM SoochiMaster WITH(NOLOCK) 
	INNER JOIN SwayamsevakMaster OwnerSwayamsevak WITH(NOLOCK) ON OwnerSwayamsevak.SwayamsevakID=SoochiMaster.OwnerSwayamsevakID
	LEFT JOIN StaticMaster SoochiStatus WITH(NOLOCK) ON SoochiStatus.PraantID=@iPraantID AND SoochiStatus.EntityType='SoochiStatus'
		AND SoochiStatus.StaticID=SoochiMaster.StatusID AND SoochiStatus.IsActive=1
	WHERE SoochiMaster.IsActive=1
		AND SoochiMaster.SoochiID=@iSoochiID;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Soochis Sharing for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSoochiSharingsForApp]
	@iSoochiID INT =NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT;
	SET @iPraantID=(SELECT PraantID FROM SoochiMaster WITH(NOLOCK) WHERE SoochiID=@iSoochiID);

	/* Soochi Sharing */
	SELECT SoochiSharing.SoochiSharingID
		,SoochiSharing.PraantID
		,SoochiSharing.SoochiID
		,SoochiMaster.SoochiName
		,SoochiSharing.SwayamsevakID
		,SoochiSharing.CanEdit
		,SwayamsevakMaster.FullName AS SwayamsevakFullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,GeoUnitMaster.GeoUnitName AS DaayitvaGeoUnitName
		,LevelMaster.LevelName AS DaayitvaLevelName
		,DaayitvaMaster.DaayitvaName

		,Bhaag.GeoUnitName AS BhaagName
		,Shahar.GeoUnitName AS ShaharName
		,Nagar.GeoUnitName AS NagarName
		,UpaNagar.GeoUnitName AS UpNagarName
		,Mandal.GeoUnitName AS MandalName
		,VastiGraam.GeoUnitName AS VastiGraamName
		,Shaakhaa.GeoUnitName AS ShaakhaaName
	FROM SoochiSharing WITH(NOLOCK) 
	INNER JOIN SoochiMaster WITH(NOLOCK) ON SoochiMaster.SoochiID=SoochiSharing.SoochiID
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=SoochiSharing.SwayamsevakID
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SoochiSharing.SwayamsevakID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID

	LEFT JOIN GeoUnitMaster Shaakhaa WITH(NOLOCK) On Shaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
	LEFT JOIN GeoUnitMaster VastiGraam WITH(NOLOCK) On VastiGraam.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN GeoUnitMaster Mandal WITH(NOLOCK) ON Mandal.GeoUnitID=VastiGraam.ParentMandalID
	LEFT JOIN GeoUnitMaster Nagar WITH(NOLOCK) ON Nagar.GeoUnitID=VastiGraam.ParentNagarID
	LEFT JOIN GeoUnitMaster UpaNagar WITH(NOLOCK) ON UpaNagar.GeoUnitID=VastiGraam.ParentUpaNagarID
	LEFT JOIN GeoUnitMaster Shahar WITH(NOLOCK) ON Shahar.GeoUnitID=VastiGraam.ParentShaharID
	LEFT JOIN GeoUnitMaster Bhaag WITH(NOLOCK) ON Bhaag.GeoUnitID=VastiGraam.ParentBhaagID

	WHERE SoochiSharing.IsActive=1
		AND SoochiSharing.SoochiID=@iSoochiID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Getting Soochis Members for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSoochiMembersForApp]
	@iSoochiID INT =NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT;
	SET @iPraantID=(SELECT PraantID FROM SoochiMaster WITH(NOLOCK) WHERE SoochiID=@iSoochiID);

	/* Soochi Member */
	SELECT SoochiMember.SoochiMemberID
		,SoochiMember.PraantID
		,SoochiMember.SoochiID
		,SoochiMaster.SoochiName
		,SoochiMember.SwayamsevakID
		,SwayamsevakMaster.FullName AS SwayamsevakFullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,GeoUnitMaster.GeoUnitName AS DaayitvaGeoUnitName
		,LevelMaster.LevelName AS DaayitvaLevelName
		,DaayitvaMaster.DaayitvaName

		,Bhaag.GeoUnitName AS BhaagName
		,Shahar.GeoUnitName AS ShaharName
		,Nagar.GeoUnitName AS NagarName
		,UpaNagar.GeoUnitName AS UpaNagarName
		,Mandal.GeoUnitName AS MandalName
		,VastiGraam.GeoUnitName AS VastiGraamName
		,Shaakhaa.GeoUnitName AS ShaakhaaName
	FROM SoochiMember WITH(NOLOCK) 
	INNER JOIN SoochiMaster WITH(NOLOCK) ON SoochiMaster.SoochiID=SoochiMember.SoochiID
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=SoochiMember.SwayamsevakID
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SoochiMember.SwayamsevakID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID

	LEFT JOIN GeoUnitMaster Shaakhaa WITH(NOLOCK) On Shaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
	LEFT JOIN GeoUnitMaster VastiGraam WITH(NOLOCK) On VastiGraam.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN GeoUnitMaster Mandal WITH(NOLOCK) ON Mandal.GeoUnitID=VastiGraam.ParentMandalID
	LEFT JOIN GeoUnitMaster Nagar WITH(NOLOCK) ON Nagar.GeoUnitID=VastiGraam.ParentNagarID
	LEFT JOIN GeoUnitMaster UpaNagar WITH(NOLOCK) ON UpaNagar.GeoUnitID=VastiGraam.ParentUpaNagarID
	LEFT JOIN GeoUnitMaster Shahar WITH(NOLOCK) ON Shahar.GeoUnitID=VastiGraam.ParentShaharID
	LEFT JOIN GeoUnitMaster Bhaag WITH(NOLOCK) ON Bhaag.GeoUnitID=VastiGraam.ParentBhaagID

	WHERE SoochiMember.IsActive=1
		AND SoochiMember.SoochiID=@iSoochiID;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Saving Soochi App Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSoochiAppData]
	@iSoochiID INT=NULL
	,@iPraantID INT=NULL
	,@iOwnerSwayamsevakID INT=NULL
	,@iSoochiName NVARCHAR(50)=NULL
	,@iRemark NVARCHAR(50)=NULL
	,@iStatusID INT=NULL
	,@iModifiedBy INT=NULL
	,@oSoochiID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		IF EXISTS(SELECT 1 FROM SoochiMaster WITH(NOLOCK) WHERE OwnerSwayamsevakID=@iOwnerSwayamsevakID 
		AND SoochiName=@iSoochiName AND SoochiID!=@iSoochiID) 
		BEGIN
			Select 'Two or more Soochis with Same Name are Not Allowed' MSG
			RETURN
		END

		SET @oSoochiID=@iSoochiID;
    
		IF @iSoochiID!=0 
		BEGIN
			UPDATE SoochiMaster SET
				SoochiName=@iSoochiName
				,Remark=@iRemark
				,StatusID=@iStatusID
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE SoochiID=@iSoochiID AND OwnerSwayamsevakID=@iOwnerSwayamsevakID;
		END
		ELSE
		BEGIN
			INSERT INTO SoochiMaster(PraantID
				,OwnerSwayamsevakID
				,SoochiName
				,Remark
				,StatusID
				,ModifiedBy) 
			VALUES (@iPraantID
				,@iOwnerSwayamsevakID
				,@iSoochiName
				,@iRemark
				,@iStatusID
				,@iModifiedBy);

			SET @oSoochiID=SCOPE_IDENTITY();

		END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 25-05-2021
-- Description:	For Getting Swayamsevaks By Hierarchy
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevaksByHierarchyForApp]
	@iAppUserID INT
	,@iSearchPattern NVARCHAR(50)=NULL
	,@iOnlyKaaryakartaa BIT=NULL
	,@iOnlyLowerOrEqual BIT=NULL
AS
BEGIN
	DECLARE @PraantID INT, @PrefLangID INT, @Marathi INT, @Hindi INT
	SET @PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);

	SET NOCOUNT ON;
	SELECT SwayamsevakMaster.PraantID
		,HigherKaaryakartaa.SwayamsevakID
		,HigherKaaryakartaa.FullName
		,HigherKaaryakartaa.MobileNumber
		,HigherKaaryakartaa.Email
		,HigherKaaryakartaa.PreferredLanguageID
		,PrefLanguage.CodeForDisplay AS PreferredLanguageCode
		,HigherDaayitva.SwayamsevakDaayitvaID
		,HigherDaayitva.DaayitvaGeoUnitID
		,(CASE WHEN @PrefLangID=@Hindi THEN HigherGeoUnit.GeoUnitNameHindi
			WHEN @PrefLangID=@Marathi THEN HigherGeoUnit.GeoUnitNameMarathi
			ELSE HigherGeoUnit.GeoUnitName END) AS DaayitvaGeoUnitName
		,HigherDaayitva.DaayitvaID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
			WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,HigherDaayitva.LevelID
		,(CASE WHEN @PrefLangID=@Hindi THEN HigherLevel.LevelHindi
			WHEN @PrefLangID=@Marathi THEN HigherLevel.LevelMarathi
			ELSE HigherLevel.LevelEnglish END) AS LevelName
		,HigherDaayitva.StartYear AS DaayitvaStartYear
		,HigherDaayitva.GatividhiID
		--,GatividhiMaster.GatividhiName
		,(CASE WHEN @PrefLangID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
				WHEN @PrefLangID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
				ELSE GatividhiMaster.GatividhiName END) AS GatividhiName

		,HigherDaayitva.AayaamID
		--,AayaamMaster.AayaamName
		,(CASE WHEN @PrefLangID=@Hindi THEN AayaamMaster.AayaamNameHindi
				WHEN @PrefLangID=@Marathi THEN AayaamMaster.AayaamNameMarathi
				ELSE AayaamMaster.AayaamName END) AS AayaamName

	FROM SwayamsevakMaster WITH(NOLOCK) 
	INNER JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakDaayitva.IsCurrent=1
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	INNER JOIN SwayamsevakDaayitva HigherDaayitva WITH(NOLOCK) ON HigherDaayitva.IsCurrent=1 
		AND (HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentKshetraID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentPraantID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentMahaanagarID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentVibhaagID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentBhaagID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentNagarID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentShaharID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentMandalID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentGraamID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentVastiID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentUpaNagarID
		OR HigherDaayitva.DaayitvaGeoUnitID=GeoUnitMaster.ParentAkhilBhaaratiyaID)
	LEFT JOIN GeoUnitMaster HigherGeoUnit WITH(NOLOCK) ON HigherGeoUnit.GeoUnitID=HigherDaayitva.DaayitvaGeoUnitID
	LEFT JOIN SwayamsevakMaster HigherKaaryakartaa WITH(NOLOCK) ON HigherKaaryakartaa.SwayamsevakID=HigherDaayitva.SwayamsevakID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.StaticID=HigherKaaryakartaa.PreferredLanguageID
	LEFT JOIN LevelMaster HigherLevel WITH(NOLOCK) ON HigherLevel.LevelID=HigherDaayitva.LevelID
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=HigherDaayitva.DaayitvaID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=HigherDaayitva.GatividhiID
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=HigherDaayitva.AayaamID
	WHERE SwayamsevakMaster.SwayamsevakID=@iAppUserID
		AND (HigherKaaryakartaa.FullName LIKE CONCAT('%',@iSearchPattern,'%') OR ISNULL(@iSearchPattern,'')='')
		AND ISNULL(@iOnlyLowerOrEqual,0)=0

	UNION 
	SELECT SwayamsevakMaster.PraantID
		,LowerOrEqualSwayamsevak.SwayamsevakID
		,LowerOrEqualSwayamsevak.FullName
		,LowerOrEqualSwayamsevak.MobileNumber
		,LowerOrEqualSwayamsevak.Email
		,LowerOrEqualSwayamsevak.PreferredLanguageID
		,PrefLanguage.CodeForDisplay AS PreferredLanguageCode
		,LowerEqualSwayamsevakDaayitva.SwayamsevakDaayitvaID
		,LowerEqualSwayamsevakDaayitva.DaayitvaGeoUnitID
		,LowerEqualSwayamsevakDaayitvaGeoUnit.GeoUnitName AS DaayitvaGeoUnitName
		,LowerEqualSwayamsevakDaayitva.DaayitvaID
		,(CASE WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
			WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,LowerEqualSwayamsevakDaayitva.LevelID
		,(CASE WHEN @PrefLangID=@Hindi THEN LowerEqualSwayamsevakDaayitvaLevel.LevelHindi
			WHEN @PrefLangID=@Marathi THEN LowerEqualSwayamsevakDaayitvaLevel.LevelMarathi
			ELSE LowerEqualSwayamsevakDaayitvaLevel.LevelEnglish END) AS LevelName
		,LowerEqualSwayamsevakDaayitva.StartYear AS DaayitvaStartYear
		,LowerEqualSwayamsevakDaayitva.GatividhiID
		--,GatividhiMaster.GatividhiName
		,(CASE WHEN @PrefLangID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
				WHEN @PrefLangID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
				ELSE GatividhiMaster.GatividhiName END) AS GatividhiName

		,LowerEqualSwayamsevakDaayitva.AayaamID
		--,AayaamMaster.AayaamName
		,(CASE WHEN @PrefLangID=@Hindi THEN AayaamMaster.AayaamNameHindi
				WHEN @PrefLangID=@Marathi THEN AayaamMaster.AayaamNameMarathi
				ELSE AayaamMaster.AayaamName END) AS AayaamName
	FROM SwayamsevakMaster WITH(NOLOCK) 
	INNER JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakDaayitva.IsCurrent=1
	INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	INNER JOIN GeoUnitMaster LowerOrEqualGeoUnit WITH(NOLOCK) ON 
		(LevelMaster.LevelName='Kshetra' AND LowerOrEqualGeoUnit.ParentKshetraID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Praant' AND LowerOrEqualGeoUnit.ParentPraantID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Mahaanagar' AND LowerOrEqualGeoUnit.ParentMahaanagarID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Vibhaag' AND LowerOrEqualGeoUnit.ParentVibhaagID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Bhaag' AND LowerOrEqualGeoUnit.ParentBhaagID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Nagar' AND LowerOrEqualGeoUnit.ParentNagarID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Shahar' AND LowerOrEqualGeoUnit.ParentShaharID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Mandal' AND LowerOrEqualGeoUnit.ParentMandalID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Graam' AND LowerOrEqualGeoUnit.ParentGraamID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='Vasti' AND LowerOrEqualGeoUnit.ParentVastiID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='UpaNagar' AND LowerOrEqualGeoUnit.ParentUpaNagarID=GeoUnitMaster.GeoUnitID) OR
		(LevelMaster.LevelName='AkhilBhaaratiya' AND LowerOrEqualGeoUnit.ParentAkhilBhaaratiyaID=GeoUnitMaster.GeoUnitID) OR
		LowerOrEqualGeoUnit.GeoUnitID=GeoUnitMaster.GeoUnitID
	INNER JOIN SwayamsevakMaster LowerOrEqualSwayamsevak WITH(NOLOCK) ON (LowerOrEqualSwayamsevak.LinkedGeoUnitID=LowerOrEqualGeoUnit.GeoUnitID
		OR LowerOrEqualSwayamsevak.LinkedShaakhaaID=LowerOrEqualGeoUnit.GeoUnitID)
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.StaticID=LowerOrEqualSwayamsevak.PreferredLanguageID
	LEFT JOIN SwayamsevakDaayitva LowerEqualSwayamsevakDaayitva WITH(NOLOCK) ON LowerEqualSwayamsevakDaayitva.SwayamsevakID=LowerOrEqualSwayamsevak.SwayamsevakID
		AND LowerEqualSwayamsevakDaayitva.IsCurrent=1 AND LowerEqualSwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster LowerEqualSwayamsevakDaayitvaGeoUnit WITH(NOLOCK) ON LowerEqualSwayamsevakDaayitvaGeoUnit.GeoUnitID=LowerEqualSwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN LevelMaster LowerEqualSwayamsevakDaayitvaLevel WITH(NOLOCK) ON LowerEqualSwayamsevakDaayitvaLevel.LevelID=LowerEqualSwayamsevakDaayitva.LevelID
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=LowerEqualSwayamsevakDaayitva.DaayitvaID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=LowerEqualSwayamsevakDaayitva.GatividhiID
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=LowerEqualSwayamsevakDaayitva.AayaamID
	WHERE SwayamsevakMaster.SwayamsevakID=@iAppUserID
		AND (LowerOrEqualSwayamsevak.FullName LIKE CONCAT('%',@iSearchPattern,'%') OR ISNULL(@iSearchPattern,'')='')
		AND ((ISNULL(@iOnlyKaaryakartaa,0)=1 AND LowerEqualSwayamsevakDaayitva.SwayamsevakDaayitvaID IS NOT NULL) OR
			(ISNULL(@iOnlyKaaryakartaa,0)=0 AND (LowerEqualSwayamsevakDaayitva.SwayamsevakDaayitvaID IS NULL 
				OR LowerEqualSwayamsevakDaayitva.SwayamsevakDaayitvaID IS NOT NULL)));            

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Soochi Sharing Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSoochiSharingAppData]
	@iSoochiSharingID INT
	,@iPraantID INT=NULL
	,@iSoochiID INT=NULL
	,@iSwayamsevakID INT=NULL
	,@iCanEdit BIT=NULL
	,@iSourceSoochiID INT=NULL
	,@iModifiedBy INT=NULL
	,@oSoochiSharingID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY
	IF EXISTS(SELECT 1 FROM SoochiSharing WITH(NOLOCK) WHERE SoochiID=@iSoochiID 
		AND SwayamsevakID=@iSwayamsevakID AND SoochiSharingID!=@iSoochiSharingID)
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('The Soochi Has Already Been Shared with This Swayamsevak',11,1)
		RETURN
	END

	IF @iSoochiID=@iSourceSoochiID 
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('Can not Add Members to a Soochi from Itself',11,1)
		RETURN
	END

	SET @oSoochiSharingID=@iSoochiSharingID;

	/* For adding individual Swayamsevak */
	IF @iSwayamsevakID IS NOT NULL
	BEGIN
		IF @iSoochiSharingID!=0
		BEGIN
			UPDATE SoochiSharing SET
				CanEdit=@iCanEdit
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE SoochiID=@iSoochiID AND SoochiSharingID=@iSoochiSharingID;       
		END
		ELSE
		BEGIN
			INSERT INTO SoochiSharing(PraantID
				,SoochiID
				,SwayamsevakID
				,CanEdit
				,ModifiedBy) 
			VALUES (@iPraantID
				,@iSoochiID
				,@iSwayamsevakID
				,@iCanEdit
				,@iModifiedBy);

			SET @oSoochiSharingID=SCOPE_IDENTITY();

		END
	END

	/* For adding multiple Swayamsevaks from a specified Soochi */
	IF @iSourceSoochiID IS NOT NULL
	BEGIN
		INSERT INTO SoochiSharing(PraantID
			,SoochiID
			,SwayamsevakID
			,CanEdit
			,ModifiedBy) 
		SELECT @iPraantID
			,@iSoochiID
			,SM.SwayamsevakID
			,@iCanEdit
			,@iModifiedBy
		FROM SoochiMember SM
		WHERE SM.SoochiID=@iSourceSoochiID
			AND SM.IsActive=1;

		SET @oSoochiSharingID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Soochi Member Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSoochiMemberAppData]
	@iSoochiMemberID INT
	,@iPraantID INT=NULL
	,@iSoochiID INT=NULL
	,@iSwayamsevakID INT=NULL
	,@iSourceSoochiID INT=NULL
	,@iModifiedBy INT=NULL
	,@oSoochiMemberID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

	IF EXISTS(SELECT 1 FROM SoochiMember WITH(NOLOCK) WHERE SoochiID=@iSoochiID 
		AND SwayamsevakID=@iSwayamsevakID AND SoochiMemberID!=@iSoochiMemberID)
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('This Swayamsevak Has Already Been Added',11,1)
		RETURN
	END

	IF @iSoochiID=@iSourceSoochiID
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('Can not Add Members to a Soochi from Itself',11,1)
		RETURN
	END

	SET @oSoochiMemberID=@iSoochiMemberID;

	/* For adding individual Swayamsevak */
	IF ISNULL(@iSwayamsevakID,0)!=0 AND @iSoochiMemberID=0
	BEGIN
		INSERT INTO SoochiMember(PraantID
			,SoochiID
			,SwayamsevakID
			,ModifiedBy) 
		VALUES (@iPraantID
			,@iSoochiID
			,@iSwayamsevakID
			,@iModifiedBy);
        
		SET @oSoochiMemberID=SCOPE_IDENTITY();

	END

	/* For adding multiple Swayamsevaks from a specified Soochi */
	IF @iSourceSoochiID IS NOT NULL
	BEGIN
		INSERT INTO SoochiMember(PraantID
			,SoochiID
			,SwayamsevakID
			,ModifiedBy)
		SELECT @iPraantID
			,@iSoochiID
			,SM.SwayamsevakID
			,@iModifiedBy
		FROM SoochiMember SM
		WHERE SM.SoochiID=@iSourceSoochiID
			AND SM.IsActive=1;

		SET @oSoochiMemberID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Deleting Soochi Sharing Data
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSoochiSharingAppData]
	@iSoochiID INT
	,@iSoochiSharingID INT
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY
		DELETE FROM SoochiSharing 
		WHERE SoochiID=@iSoochiID AND SoochiSharingID=@iSoochiSharingID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Deleting Soochi Data
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSoochiForApp]
	@iSoochiID INT
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_SoochiOwnerID INT;

	BEGIN TRY
	SET @I_SoochiOwnerID=(SELECT OwnerSwayamsevakID FROM SoochiMaster WITH(NOLOCK) WHERE SoochiID=@iSoochiID);
	
	IF @I_SoochiOwnerID!=@iModifiedBy
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('You are Not Soochi Owner; Can not Delete Soochi.',11,1)
		RETURN
	END

	DELETE FROM SoochiMember WHERE SoochiID=@iSoochiID;
	DELETE FROM SoochiSharing WHERE SoochiID=@iSoochiID;
	DELETE FROM SoochiMaster WHERE SoochiID=@iSoochiID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Deleting Soochi Member Data
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSoochiMemberAppData]
	@iSoochiID INT
	,@iSoochiMemberID INT
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    

	BEGIN TRY
		DELETE FROM SoochiMember 
		WHERE SoochiID=@iSoochiID AND SoochiMemberID=@iSoochiMemberID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Saving Abhiyaan Vrutta Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAbhiyaanVruttaAppData]
	@iAbhiyaanVruttaID INT
	,@iPraantID INT=NULL
	,@iAbhiyaanID INT=NULL
    ,@iVruttaDate NVARCHAR(10)=NULL
    ,@iGeoUnitID INT=NULL
    ,@iMenCount INT=NULL
    ,@iWomenCount INT=NULL
    ,@iHouseCount INT=NULL
    ,@iC1 INT=NULL
    ,@iC2 INT=NULL
    ,@iC3 INT=NULL
    ,@iCashOnRcpt INT=NULL
    ,@iCashRcptCount INT=NULL
    ,@iChqRcptCount INT=NULL
    ,@iChqCount INT=NULL
    ,@iChqAmount INT=NULL
    ,@iRemark NVARCHAR(100)=NULL    
	,@iModifiedBy INT=NULL
    ,@oAbhiyaanVruttaID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_VruttaDate DATETIME;

	BEGIN TRY

	SET @oAbhiyaanVruttaID=@iAbhiyaanVruttaID;
	SET @I_VruttaDate=CONVERT(DATE, CONCAT(SUBSTRING(@iVruttaDate,7,4), '-', SUBSTRING(@iVruttaDate,4,2), '-', SUBSTRING(@iVruttaDate,1,2)));
	
	/* Do not allow Vrutta for future date */
	IF @I_VruttaDate>GETDATE()
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('Can not update Vrutta for future date',11,1)
		RETURN
	END

	IF ISNULL(@iModifiedBy,0)!=0 
	BEGIN
	IF EXISTS (SELECT 1 FROM AbhiyaanVrutta WHERE AbhiyaanID=@iAbhiyaanID AND VruttaDate=@I_VruttaDate 
			AND GeoUnitID=@iGeoUnitID AND IsActive=1) 
	BEGIN
		UPDATE AbhiyaanVrutta SET
			/*MenCount=iMenCount
            		,WomenCount=iWomenCount*/
            HouseCount=@iHouseCount
            ,C1=@iC1
            ,C2=@iC2
            ,C3=@iC3
            ,CashOnCoupon=(ISNULL(@iC1,0)*10 + ISNULL(@iC2,0) * 100 + ISNULL(@iC3,0) * 1000)
            ,CashOnRcpt=@iCashOnRcpt
            ,CashRcptCount=@iCashRcptCount
            ,ChqRcptCount=@iChqRcptCount
            ,ChqCount=@iChqCount
            ,ChqAmount=@iChqAmount
            ,Remark=@iRemark
            ,ModifiedBy=@iModifiedBy
            ,ModifiedDate=GETDATE()
		WHERE AbhiyaanID=@iAbhiyaanID AND VruttaDate=@I_VruttaDate AND GeoUnitID=@iGeoUnitID;
        SET @oAbhiyaanVruttaID=(SELECT AbhiyaanVruttaID FROM AbhiyaanVrutta 
			WHERE AbhiyaanID=@iAbhiyaanID AND VruttaDate=@I_VruttaDate 
			AND GeoUnitID=@iGeoUnitID AND IsActive=1);
	END
	ELSE
	BEGIN
		INSERT INTO AbhiyaanVrutta(PraantID
			,AbhiyaanID
			,VruttaDate
            ,GeoUnitID
            /*,MenCount
            ,WomenCount*/
            ,HouseCount
            ,C1
            ,C2
            ,C3
            ,CashOnCoupon
            ,CashOnRcpt
            ,CashRcptCount
            ,ChqRcptCount
            ,ChqCount
            ,ChqAmount
            ,Remark
            ,ModifiedBy) 
		VALUES (@iPraantID
			,@iAbhiyaanID
			,@I_VruttaDate
            ,@iGeoUnitID
            /*,iMenCount
            ,iWomenCount*/
            ,@iHouseCount
            ,@iC1
            ,@iC2
            ,@iC3
            ,(ISNULL(@iC1,0)*10 + ISNULL(@iC2,0) * 100 + ISNULL(@iC3,0) * 1000)
            ,@iCashOnRcpt
            ,@iCashRcptCount
            ,@iChqRcptCount
            ,@iChqCount
            ,@iChqAmount
            ,@iRemark
            ,@iModifiedBy);
        
		SET @oAbhiyaanVruttaID=SCOPE_IDENTITY();

	END
	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	For Getting Abhiyaan Vrutta Data
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanVruttaForApp]
	@iAppUserID INT
    ,@iAbhiyaanID INT=NULL
    ,@iVruttaDateFrom NVARCHAR(10)=NULL
    ,@iVruttaDateTo NVARCHAR(10)=NULL
	,@iLastAVID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_DateFrom DATETIME, @I_DateTo DATETIME;
    DECLARE @I_DaayitvaForIDAbhiyaan INT, @I_DaayitvaForIDSangha INT, @My_DaayitvaGeoUnitID INT, @I_VastiLEvelID INT;
    DECLARE @My_DaayitvaLevelName NVARCHAR(20);

    SET @I_VastiLevelID=(SELECT LevelID FROM LevelMaster WHERE PraantID=1 AND LevelName='Vasti');
	SET @I_DaayitvaForIDAbhiyaan=(SELECT StaticID FROM StaticMaster WHERE PraantID=1 AND EntityType='DaayitvaFor' 
		AND Code='Abhiyaan');
	SET @I_DaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WHERE PraantID=1 AND EntityType='DaayitvaFor' 
		AND Code='Sangha');
	SET @My_DaayitvaGeoUnitID=(SELECT TOP 1 SwayamsevakDaayitva.DaayitvaGeoUnitID FROM SwayamsevakDaayitva 
	INNER JOIN DaayitvaMaster ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
		AND DaayitvaMaster.DaayitvaForID IN (@I_DaayitvaForIDSangha,@I_DaayitvaForIDAbhiyaan)
	INNER JOIN LevelMaster ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1 
		ORDER BY LevelMaster.Hierarchy);
	SET @My_DaayitvaLevelName=(SELECT TOP 1 LevelMaster.LevelName FROM SwayamsevakDaayitva 
	INNER JOIN DaayitvaMaster ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
		AND DaayitvaMaster.DaayitvaForID IN (@I_DaayitvaForIDSangha,@I_DaayitvaForIDAbhiyaan)
	INNER JOIN LevelMaster ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1 
		ORDER BY LevelMaster.Hierarchy);

    IF ISNULL(@iVruttaDateFrom,'')=''
		SET @I_DateFrom=(SELECT StartDate FROM AbhiyaanMaster WHERE AbhiyaanID=@iAbhiyaanID);
	ELSE
		SET @I_DateFrom=CONVERT(DATE, CONCAT(SUBSTRING(@iVruttaDateFrom,7,4), '-'
			, SUBSTRING(@iVruttaDateFrom,4,2), '-', SUBSTRING(@iVruttaDateFrom,1,2)));

    IF ISNULL(@iVruttaDateTo,'')=''
		SET @I_DateTo=NULL;
	ELSE 
		SET @I_DateTo=CONVERT(DATE, CONCAT(SUBSTRING(@iVruttaDateTo,7,4), '-'
			, SUBSTRING(@iVruttaDateTo,4,2), '-', SUBSTRING(@iVruttaDateTo,1,2)));

	/* Abhiyaan Vrutta */
	SELECT AbhiyaanVrutta.AbhiyaanVruttaID
		,AbhiyaanVrutta.PraantID
        ,AbhiyaanVrutta.AbhiyaanID
        ,AbhiyaanVrutta.VruttaDate
        ,AbhiyaanVrutta.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
        ,AbhiyaanVrutta.MenCount
        ,AbhiyaanVrutta.WomenCount
        ,AbhiyaanVrutta.HouseCount
        ,AbhiyaanVrutta.C1
        ,AbhiyaanVrutta.C2
        ,AbhiyaanVrutta.C3
        ,AbhiyaanVrutta.CashOnCoupon
	,AbhiyaanVrutta.CashOnRcpt
	,AbhiyaanVrutta.CashRcptCount
	,AbhiyaanVrutta.ChqRcptCount
        ,AbhiyaanVrutta.ChqCount
        ,AbhiyaanVrutta.ChqAmount
        ,AbhiyaanVrutta.Remark
	FROM AbhiyaanVrutta
    INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
		/*AND GeoUnitMaster.LevelID=I_VastiLevelID*/
    WHERE AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID
		AND AbhiyaanVrutta.VruttaDate>=@I_DateFrom 
        AND (AbhiyaanVrutta.VruttaDate<=@I_DateTo OR @I_DateTo IS NULL)
	AND AbhiyaanVrutta.AbhiyaanVruttaID>ISNULL(@iLastAVID,0)
		AND ((@My_DaayitvaLevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Praant' AND GeoUnitMaster.ParentPraantID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Graam' AND GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID));

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To check if version  is compatible 
-- ======================================================
ALTER PROCEDURE [dbo].[spIsVersionCompatibleForApp]
	@iAppUserID INT=NULL
	,@iVersionNumber NVARCHAR(20)
	,@oIsVersionCompatible BIT OUTPUT
	,@oIsDataSyncRequired BIT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LastLoginTimestamp DATETIME, @DataUpdatedTimestamp DATETIME, @PraantID INT  

	SET @oIsVersionCompatible=0;
	SET @oIsDataSyncRequired=1;

	IF ISNULL(@iAppUserID,0)=0 
		SET @oIsDataSyncRequired=1;
	ELSE
	BEGIN
		SELECT @LastLoginTimestamp=LogInTimeStamp, @PraantID=PraantID FROM LogInHistory WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
		SELECT @DataUpdatedTimestamp=DataUpdatedTimeStamp FROM PraantMaster WITH(NOLOCK)
		WHERE PraantID=@PraantID;

		IF @LastLoginTimestamp<=@DataUpdatedTimestamp
			SET @oIsDataSyncRequired=1;
		ELSE
			SET @oIsDataSyncRequired=0;
	END

	IF EXISTS (SELECT 1 FROM AppVersion WITH(NOLOCK) WHERE VersionNumber=@iVersionNumber 
			AND IsLatest=1 AND IsActive=1)
		SET @oIsVersionCompatible=1;
	ELSE
		SET @oIsVersionCompatible=0;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Change App Password
-- ======================================================
ALTER PROCEDURE [dbo].[spChangeAppPassword]
	@iAppUserID INT
	,@iOldPassword NVARCHAR(50)
    ,@iNewPassword NVARCHAR(50)
    ,@iPraantID INT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

    IF EXISTS(SELECT 1 FROM SwayamsevakMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND SwayamsevakID=@iAppUserID
		AND AppPassword=@iOldPassword)
		UPDATE SwayamsevakMaster SET
			AppPassword=@iNewPassword
			,IsFirstLogin=0
            ,ModifiedDate=GETDATE()
		WHERE PraantID=@iPraantID AND SwayamsevakID=@iAppUserID;
    ELSE
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('Incorrect Data; Please try again',11,1)
		RETURN
    END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Vishesh Vyakti Data
-- ======================================================
ALTER PROCEDURE [dbo].[spGetVisheshVyaktisAppData]
	@iAppUserID INT 
	,@iBhaagID INT=NULL
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iMandalID INT=NULL
	,@iGraamID INT=NULL
	,@iVastiID INT=NULL
    ,@iCategoryID INT=NULL
	,@iSearchCriteria NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @My_DaayitvaGeoUnitID INT;
    DECLARE @My_DaayitvaLevelName NVARCHAR(20);

	SET @My_DaayitvaGeoUnitID=(SELECT TOP 1 SwayamsevakDaayitva.DaayitvaGeoUnitID FROM SwayamsevakDaayitva 
		INNER JOIN LevelMaster ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
			AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1 
		ORDER BY LevelMaster.Hierarchy DESC);

	SET @My_DaayitvaLevelName=(SELECT TOP 1 LevelMaster.LevelName FROM SwayamsevakDaayitva 
		INNER JOIN LevelMaster ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
			AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1 
		ORDER BY LevelMaster.Hierarchy DESC);

    SELECT VisheshVyaktiMaster.VisheshVyaktiID
		,VisheshVyaktiMaster.PraantID
        ,VisheshVyaktiMaster.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
        ,VisheshVyaktiMaster.VisheshVyaktiName
        ,VisheshVyaktiMaster.MobileNumber
        ,VisheshVyaktiMaster.VisheshVyaktiCategoryID
        ,StaticMaster.CodeForDisplay AS VisheshVyaktiCategoryCode
        ,VisheshVyaktiMaster.OtherCategoryCode
        ,VisheshVyaktiMaster.CreatedBy
		,VisheshVyaktiMaster.Remark
        ,SwayamsevakMaster.FullName AS CreatedByName
        ,SwayamsevakMaster.MobileNumber AS CreatedByMobileNumber
        ,VisheshVyaktiMaster.CreatedDate
    FROM VisheshVyaktiMaster
    INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=VisheshVyaktiMaster.GeoUnitID
    INNER JOIN SwayamsevakMaster ON SwayamsevakMaster.SwayamsevakID=VisheshVyaktiMaster.CreatedBy
    LEFT JOIN StaticMaster ON StaticMaster.StaticID=VisheshVyaktiMaster.VisheshVyaktiCategoryID
    WHERE ((@My_DaayitvaLevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@My_DaayitvaGeoUnitID) 
		OR (@My_DaayitvaLevelName='Praant' AND GeoUnitMaster.ParentPraantID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Graam' AND GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID)
		)
		AND (GeoUnitMaster.ParentBhaagID=@iBhaagID OR @iBhaagID IS NULL)
		AND (GeoUnitMaster.ParentShaharID=@iShaharID OR @iShaharID IS NULL)
		AND (GeoUnitMaster.ParentNagarID=@iNagarID OR @iNagarID IS NULL)
		AND (GeoUnitMaster.ParentMandalID=@iMandalID OR @iMandalID IS NULL)
		AND (GeoUnitMaster.GeoUnitID=@iGraamID OR @iGraamID IS NULL)
		AND (GeoUnitMaster.GeoUnitID=@iVastiID OR @iVastiID IS NULL)
		AND (VisheshVyaktiMaster.VisheshVyaktiCategoryID=@iCategoryID OR @iCategoryID IS NULL)
		AND ((VisheshVyaktiMaster.VisheshVyaktiName LIKE CONCAT('%',@iSearchCriteria,'%')) 
			OR (VisheshVyaktiMaster.MobileNumber LIKE CONCAT('%',@iSearchCriteria,'%'))
			OR @iSearchCriteria IS NULL);

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Vishesh Vyakti Details
-- ======================================================
ALTER PROCEDURE [dbo].[spGetVisheshVyaktiDetailsForApp]
	@iVisheshVyaktiID INT 
AS
BEGIN
	SET NOCOUNT ON;
    
    SELECT VisheshVyaktiMaster.VisheshVyaktiID
		,VisheshVyaktiMaster.PraantID
        ,VisheshVyaktiMaster.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
        ,VisheshVyaktiMaster.VisheshVyaktiName
        ,VisheshVyaktiMaster.MobileNumber
        ,VisheshVyaktiMaster.VisheshVyaktiCategoryID
        ,StaticMaster.CodeForDisplay AS VisheshVyaktiCategoryCode
        ,VisheshVyaktiMaster.OtherCategoryCode
        ,VisheshVyaktiMaster.CreatedBy
		,VisheshVyaktiMaster.Remark
        ,SwayamsevakMaster.FullName AS CreatedByName
        ,SwayamsevakMaster.MobileNumber AS CreatedByMobileNumber
        ,VisheshVyaktiMaster.CreatedDate
    FROM VisheshVyaktiMaster
    INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=VisheshVyaktiMaster.GeoUnitID
    INNER JOIN SwayamsevakMaster ON SwayamsevakMaster.SwayamsevakID=VisheshVyaktiMaster.CreatedBy
    LEFT JOIN StaticMaster ON StaticMaster.StaticID=VisheshVyaktiMaster.VisheshVyaktiCategoryID
    WHERE VisheshVyaktiMaster.VisheshVyaktiID=@iVisheshVyaktiID;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save Vishesh Vyakti Details
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveVisheshVyaktiAppData]
	@iVisheshVyaktiID INT
	,@iPraantID INT=NULL
    ,@iGeoUnitID INT=NULL
    ,@iVisheshVyaktiName NVARCHAR(50)=NULL
    ,@iMobileNumber NVARCHAR(20)=NULL
    ,@iVisheshVyaktiCategoryID INT=NULL
    ,@iOtherCategoryCode NVARCHAR(50)=NULL
    ,@iRemark NVARCHAR(50)=NULL
    ,@iAppUserID INT=NULL
    ,@oVisheshVyaktiID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

    IF EXISTS(SELECT 1 FROM VisheshVyaktiMaster WHERE VisheshVyaktiName=@iVisheshVyaktiName 
		AND MobileNumber=@iMobileNumber AND VisheshVyaktiID!=@iVisheshVyaktiID)
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('Vishesh Vyakti Record Already Entered',11,1)
		RETURN
	END

	SET @oVisheshVyaktiID=@iVisheshVyaktiID;
    
	IF @iVisheshVyaktiID!=0
		UPDATE VisheshVyaktiMaster SET
            VisheshVyaktiName=@iVisheshVyaktiName
            ,MobileNumber=@iMobileNumber
			,VisheshVyaktiCategoryID=@iVisheshVyaktiCategoryID
            ,OtherCategoryCode=@iOtherCategoryCode
            ,Remark=@iRemark
            ,ModifiedBy=@iAppUserID
            ,ModifiedDate=GETDATE()
		WHERE VisheshVyaktiID=@iVisheshVyaktiID;       
	ELSE
	BEGIN
		INSERT INTO VisheshVyaktiMaster(
			PraantID
			,GeoUnitID
			,VisheshVyaktiName
			,MobileNumber
            ,VisheshVyaktiCategoryID
            ,OtherCategoryCode
            ,Remark
            ,CreatedBy
            ,ModifiedBy
            ,ModifiedDate) 
		VALUES (
			@iPraantID
			,@iGeoUnitID
			,@iVisheshVyaktiName
			,@iMobileNumber
            ,@iVisheshVyaktiCategoryID
            ,@iOtherCategoryCode
            ,@iRemark
            ,@iAppUserID
            ,@iAppUserID
            ,GETDATE());
        
		SET @oVisheshVyaktiID=SCOPE_IDENTITY();

	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save My Profile
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveMyProfileAppData]
	@iSwayamsevakID  INT,
	@iFieldName NVARCHAR(50),
	@iFieldValue NVARCHAR(100)
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

	IF @iFieldName='FullName'
		UPDATE SwayamsevakMaster 
        SET 
			FullName = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='MobileNumber'
        UPDATE SwayamsevakMaster 
        SET 
			MobileNumber = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='Email'
        UPDATE SwayamsevakMaster 
        SET 
			Email = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='BloodGroupID'
        UPDATE SwayamsevakOtherInfo 
        SET 
			BloodGroupID = CONVERT(INT, @iFieldValue),
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='MotherTongueID'
        UPDATE SwayamsevakOtherInfo 
        SET 
			MotherTongueID = CONVERT(INT, @iFieldValue),
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='BirthDate'
        UPDATE SwayamsevakOtherInfo 
        SET 
			BirthDate = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='SanghaPraveshYear'
        UPDATE SwayamsevakOtherInfo 
        SET 
			SanghaPraveshYear = CONVERT(INT, @iFieldValue),
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='FacebookUsage'
        UPDATE SwayamsevakOtherInfo 
        SET 
			FacebookUsage = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='TwitterUsage'
        UPDATE SwayamsevakOtherInfo 
        SET 
			TwitterUsage = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='KooUsage'
        UPDATE SwayamsevakOtherInfo 
        SET 
			KooUsage = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='InstagramUsage'
        UPDATE SwayamsevakOtherInfo 
        SET 
			InstagramUsage = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	--ELSE IF  @iFieldName='Education'
 --       UPDATE SwayamsevakOtherInfo 
 --       SET 
	--		Education = @iFieldValue,
 --           ModifiedBy = @iSwayamsevakID,
 --           ModifiedDate = GETDATE()
	--	WHERE 
	--		SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='AppPassword'
        UPDATE SwayamsevakMaster 
        SET 
			AppPassword = @iFieldValue,
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='PreferredLanguageID'
        UPDATE SwayamsevakMaster 
        SET 
			PreferredLanguageID = CONVERT(INT, @iFieldValue),
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE IF  @iFieldName='IsActive'
        UPDATE SwayamsevakMaster 
        SET 
			IsActive = CONVERT(BIT, @iFieldValue),
            ModifiedBy = @iSwayamsevakID,
            ModifiedDate = GETDATE()
		WHERE 
			SwayamsevakID = @iSwayamsevakID;
	ELSE
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('No Such Field Exists in Table',11,1)
		RETURN
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Abhiyaan Participants
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanParticipantsForApp]
	@iGeoUnitID INT
	,@iSearchCriteria NVARCHAR(50)=NULL
    ,@iAbhiyaanParticipantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
    DECLARE @I_GeoUnitLevelName NVARCHAR(50);

	SET @I_GeoUnitLevelName=(SELECT LevelName FROM GeoUnitMaster 
		INNER JOIN LevelMaster ON LevelMaster.LevelID=GeoUnitMaster.LevelID 
        WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID AND GeoUnitMaster.IsActive=1);

	SELECT AbhiyaanParticipant.AbhiyaanParticipantID
		,AbhiyaanParticipant.PraantID
		,AbhiyaanParticipant.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
		,AbhiyaanParticipant.AbhiyaanID
		,AbhiyaanParticipant.ParticipantName
		,AbhiyaanParticipant.MobileNumber
		,AbhiyaanParticipant.GenderID
        ,StaticMaster.CodeForDisplay AS GenderCode
	FROM AbhiyaanParticipant
    INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanParticipant.GeoUnitID
    LEFT JOIN StaticMaster ON StaticMaster.StaticID=AbhiyaanParticipant.GenderID AND StaticMaster.PraantID=AbhiyaanParticipant.PraantID
    WHERE (@iGeoUnitID IS NULL OR ((@I_GeoUnitLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Graam' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)))
        AND (AbhiyaanParticipant.AbhiyaanParticipantID=@iAbhiyaanParticipantID OR @iAbhiyaanParticipantID IS NULL)
        AND AbhiyaanParticipant.IsActive=1
		AND (ISNULL(@iSearchCriteria,'')='' OR AbhiyaanParticipant.ParticipantName LIKE CONCAT('%', @iSearchCriteria, '%')
			OR AbhiyaanParticipant.MobileNumber LIKE CONCAT('%', @iSearchCriteria, '%') );
            
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save Abhiyaan Participant Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAbhiyaanParticipantAppData]
	@iAbhiyaanParticipantID INT
	,@iPraantID INT
	,@iGeoUnitID INT
	,@iAbhiyaanID INT
	,@iParticipantName NVARCHAR(50)
	,@iMobileNumber NVARCHAR(20)
	,@iGenderID INT
	,@iAppUserID INT
	,@oAbhiyaanParticipantID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

	IF EXISTS(SELECT 1 FROM AbhiyaanParticipant WHERE ParticipantName=@iParticipantName 
		AND MobileNumber=@iMobileNumber AND GeoUnitID=@iGeoUnitID AND AbhiyaanID=@iAbhiyaanID
		AND AbhiyaanParticipantID!=@iAbhiyaanParticipantID)
	BEGIN
		ROLLBACK TRANSACTION
		RAISERROR('Abhiyaan Participant Record Already Entered',11,1)
		RETURN
	END

	SET @oAbhiyaanParticipantID=@iAbhiyaanParticipantID;
    
	IF @iAbhiyaanParticipantID!=0
		UPDATE AbhiyaanParticipant SET
			ParticipantName=@iParticipantName
			,MobileNumber=@iMobileNumber
			,GenderID=@iGenderID
			,ModifiedBy=@iAppUserID
			,ModifiedDate=GETDATE()
		WHERE AbhiyaanParticipantID=@iAbhiyaanParticipantID;       
	ELSE
	BEGIN
		INSERT INTO AbhiyaanParticipant(
			PraantID
			,GeoUnitID
			,AbhiyaanID
			,ParticipantName
			,MobileNumber
			,GenderID
			,ModifiedBy
			,ModifiedDate) 
		VALUES (
			@iPraantID
			,@iGeoUnitID
			,@iAbhiyaanID
			,@iParticipantName
			,@iMobileNumber
			,@iGenderID
			,@iAppUserID
			,GETDATE());
        
		SET @oAbhiyaanParticipantID=SCOPE_IDENTITY();
	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Abhiyaan Attendance Grid
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanAttendanceForApp]
	@iGeoUnitID INT=NULL
	,@iWorkDateStr NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	/* iWorkDateStr must be in dd-MM-yyyy format */
    DECLARE @I_GeoUnitLevelName NVARCHAR(50);
    DECLARE @I_WorkDate DATE;

	SET @I_WorkDate=CONVERT(DATE, CONCAT(SUBSTRING(@iWorkDateStr,7,4), '-', SUBSTRING(@iWorkDateStr,4,2), '-', SUBSTRING(@iWorkDateStr,1,2)));

	SET @I_GeoUnitLevelName=(SELECT LevelName FROM GeoUnitMaster 
		INNER JOIN LevelMaster ON LevelMaster.LevelID=GeoUnitMaster.LevelID 
        WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID AND GeoUnitMaster.IsActive=1);

	SELECT ISNULL(AbhiyaanAttendance.AbhiyaanAttendanceID,0) AS AbhiyaanAttendanceID
		,AbhiyaanParticipant.PraantID
		,AbhiyaanParticipant.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
		,AbhiyaanParticipant.AbhiyaanID
		,AbhiyaanParticipant.AbhiyaanParticipantID
		,AbhiyaanParticipant.ParticipantName
		,AbhiyaanAttendance.WorkDate
		,AbhiyaanAttendance.IsPresent
	FROM AbhiyaanParticipant
    INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanParticipant.GeoUnitID
    LEFT JOIN AbhiyaanAttendance ON AbhiyaanAttendance.AbhiyaanParticipantID=AbhiyaanParticipant.AbhiyaanParticipantID
		AND (AbhiyaanAttendance.WorkDate=@I_WorkDate OR ISNULL(@iWorkDateStr,'')='')
    LEFT JOIN StaticMaster ON StaticMaster.StaticID=AbhiyaanParticipant.GenderID AND StaticMaster.PraantID=AbhiyaanParticipant.PraantID
    WHERE (@iGeoUnitID IS NULL OR ((@I_GeoUnitLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Graam' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
		OR (@I_GeoUnitLevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)))
        AND AbhiyaanParticipant.IsActive=1
	ORDER BY AbhiyaanParticipant.ParticipantName;
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save Abhiyaan Attendance Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAbhiyaanAttendanceAppData]
	@iAbhiyaanAttendanceID INT
	,@iPraantID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iAbhiyaanID INT=NULL
	,@iAbhiyaanParticipantID INT=NULL
	,@iWorkDateStr NVARCHAR(10)=NULL
	,@iIsPresent BIT=NULL
	,@iAppUserID INT=NULL
	,@oAbhiyaanAttendanceID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

	DECLARE @I_WorkDate DATE;
	SET @I_WorkDate=CONVERT(DATE, CONCAT(SUBSTRING(@iWorkDateStr,7,4), '-'
			, SUBSTRING(@iWorkDateStr,4,2), '-', SUBSTRING(@iWorkDateStr,1,2)));

	IF EXISTS(SELECT 1 FROM AbhiyaanAttendance WHERE AbhiyaanParticipantID=@iAbhiyaanParticipantID 
		AND WorkDate=@I_WorkDate AND GeoUnitID=@iGeoUnitID AND AbhiyaanID=@iAbhiyaanID) 
	BEGIN
		SET @oAbhiyaanAttendanceID=(SELECT AbhiyaanAttendanceID FROM AbhiyaanAttendance 
			WHERE AbhiyaanParticipantID=@iAbhiyaanParticipantID 
			AND WorkDate=@I_WorkDate AND GeoUnitID=@iGeoUnitID AND AbhiyaanID=@iAbhiyaanID);
		UPDATE AbhiyaanAttendance SET
			IsPresent=@iIsPresent
			,ModifiedBy=@iAppUserID
			,ModifiedDate=GETDATE()
		WHERE AbhiyaanAttendanceID=@iAbhiyaanAttendanceID;
	END
	ELSE
	BEGIN
		INSERT INTO AbhiyaanAttendance(
			PraantID
			,GeoUnitID
			,AbhiyaanID
			,AbhiyaanParticipantID
			,WorkDate
			,IsPresent
			,ModifiedBy
			,ModifiedDate) 
		VALUES (
			@iPraantID
			,@iGeoUnitID
			,@iAbhiyaanID
			,@iAbhiyaanParticipantID
			,@I_WorkDate
			,@iIsPresent
			,@iAppUserID
			,GETDATE());

		SET @oAbhiyaanAttendanceID=SCOPE_IDENTITY();

	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Abhiyaan Vrutta By Geo Unit
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanVruttaByGeoUnitForApp]
	@iGeoUnitID INT=NULL
	,@iAbhiyaanID INT=NULL
	,@iVruttaDateFrom NVARCHAR(10)=NULL
	,@iVruttaDateTo NVARCHAR(10)=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_LevelName NVARCHAR(20); 
	DECLARE @I_GeoUnitName NVARCHAR(250);
	DECLARE @I_PraantID INT, @I_LevelID INT, @I_GenderIDMale INT, @I_GenderIDFemale INT;
	DECLARE @I_DateFrom DATETIME, @I_DateTo DATETIME;

	SET @I_PraantID=(SELECT PraantID FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_LevelID=(SELECT LevelID FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_LevelName=(SELECT LevelName FROM LevelMaster WHERE LevelID=@I_LevelID);
	SET @I_GeoUnitName=(SELECT GeoUnitName FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_GenderIDMale=(SELECT StaticID FROM StaticMaster WHERE PraantID=@I_PraantID AND EntityType='Gender' AND Code='Male');
	SET @I_GenderIDFemale=(SELECT StaticID FROM StaticMaster WHERE PraantID=@I_PraantID AND EntityType='Gender' AND Code='Female');

	IF ISNULL(@iVruttaDateFrom,'')=''
		SET @I_DateFrom=(SELECT StartDate FROM AbhiyaanMaster WHERE AbhiyaanID=@iAbhiyaanID);
	ELSE
		SET @I_DateFrom=CONVERT(DATE, CONCAT(SUBSTRING(@iVruttaDateFrom,7,4), '-',
			SUBSTRING(@iVruttaDateFrom,4,2), '-', SUBSTRING(@iVruttaDateFrom,1,2)));

	IF ISNULL(@iVruttaDateTo,'')=''
		SET @I_DateTo=NULL;
	ELSE 
		SET @I_DateTo=CONVERT(DATE, CONCAT(SUBSTRING(@iVruttaDateTo,7,4), '-',
			SUBSTRING(@iVruttaDateTo,4,2), '-', SUBSTRING(@iVruttaDateTo,1,2)));

	/* Abhiyaan Participant Count */
	SELECT SUM(CASE WHEN AbhiyaanParticipant.GenderID=@I_GenderIDMale THEN 1 ELSE 0 END) AS MenCount
		,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@I_GenderIDFemale THEN 1 ELSE 0 END) AS WomenCount
	FROM AbhiyaanParticipant
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanParticipant.GeoUnitID
	WHERE AbhiyaanParticipant.AbhiyaanID=@iAbhiyaanID
		AND ((@I_LevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@iGeoUnitID)
			OR (@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID)
			OR (@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID)
			OR (@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)
			OR (@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@I_LevelName='Graam' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)
			OR (@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID));

	/* Abhiyaan Vrutta Summary */
	SELECT AbhiyaanVrutta.PraantID
		,@I_GeoUnitName AS GeoUnitName
		,SUM(ISNULL(AbhiyaanVrutta.HouseCount,0)) AS HouseCount
		,SUM(ISNULL(AbhiyaanVrutta.C1,0)) AS C1
		,SUM(ISNULL(AbhiyaanVrutta.C2,0)) AS C2
		,SUM(ISNULL(AbhiyaanVrutta.C3,0)) AS C3
		,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0)) AS CashOnCoupon
		,SUM(ISNULL(AbhiyaanVrutta.CashOnRcpt,0)) AS CashOnRcpt
		,SUM(ISNULL(AbhiyaanVrutta.CashRcptCount,0)) AS CashRcptCount
		,SUM(ISNULL(AbhiyaanVrutta.ChqRcptCount,0)) AS ChqRcptCount
		,SUM(ISNULL(AbhiyaanVrutta.ChqCount,0)) AS ChqCount
		,SUM(ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS ChqAmount
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
	WHERE AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID
		AND AbhiyaanVrutta.VruttaDate>=@I_DateFrom
		AND (AbhiyaanVrutta.VruttaDate<=@I_DateTo OR @I_DateTo IS NULL)
		AND ((@I_LevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@iGeoUnitID)
			OR (@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID)
			OR (@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID)
			OR (@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)
			OR (@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@I_LevelName='Graam' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)
			OR (@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID))
	GROUP BY AbhiyaanVrutta.PraantID;

	/* AbhiyaanVrutta Date-wise details */
	SELECT 0 AS AbhiyaanVruttaID, AbhiyaanVrutta.PraantID
		,AbhiyaanVrutta.VruttaDate
		,@I_GeoUnitName AS GeoUnitName
		,SUM(ISNULL(XX.MenCount,0)) AS MenCount
		,SUM(ISNULL(XX.WomenCount,0)) AS WomenCount
		,SUM(ISNULL(AbhiyaanVrutta.HouseCount,0)) AS HouseCount
		,SUM(ISNULL(AbhiyaanVrutta.C1,0)) AS C1
		,SUM(ISNULL(AbhiyaanVrutta.C2,0)) AS C2
		,SUM(ISNULL(AbhiyaanVrutta.C3,0)) AS C3
		,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0)) AS CashOnCoupon
		,SUM(ISNULL(AbhiyaanVrutta.CashOnRcpt,0)) AS CashOnRcpt
		,SUM(ISNULL(AbhiyaanVrutta.CashRcptCount,0)) AS CashRcptCount
		,SUM(ISNULL(AbhiyaanVrutta.ChqRcptCount,0)) AS ChqRcptCount
		,SUM(ISNULL(AbhiyaanVrutta.ChqCount,0)) AS ChqCount
		,SUM(ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS ChqAmount
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
	LEFT JOIN (SELECT AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate
			,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@I_GenderIDMale THEN 1 ELSE 0 END) AS MenCount
			,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@I_GenderIDFemale THEN 1 ELSE 0 END) AS WomenCount
		FROM AbhiyaanAttendance 
		INNER JOIN AbhiyaanParticipant ON AbhiyaanParticipant.AbhiyaanParticipantID=AbhiyaanAttendance.AbhiyaanParticipantID 
		WHERE AbhiyaanAttendance.IsPresent=1 AND AbhiyaanAttendance.AbhiyaanID=@iAbhiyaanID
		GROUP BY AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate) XX 
		ON XX.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND XX.WorkDate=AbhiyaanVrutta.VruttaDate
	WHERE AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID
		AND AbhiyaanVrutta.VruttaDate>=@I_DateFrom
		AND (AbhiyaanVrutta.VruttaDate<=@I_DateTo OR @I_DateTo IS NULL)
		AND ((@I_LevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@iGeoUnitID)
			OR (@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID)
			OR (@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID)
			OR (@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)
			OR (@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@I_LevelName='Graam' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)
			OR (@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID))
			
	GROUP BY AbhiyaanVrutta.PraantID, AbhiyaanVrutta.VruttaDate;

	/* Attendance for a date where AbhiyaanVrutta record does not exist */
	IF ISNULL(@iVruttaDateFrom,'')!='' AND @iVruttaDateFrom=@iVruttaDateTo 
		AND NOT EXISTS(SELECT 1 FROM AbhiyaanVrutta WHERE AbhiyaanVrutta.GeoUnitID=@iGeoUnitID
			AND AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID
			AND AbhiyaanVrutta.VruttaDate=@I_DateFrom)
	BEGIN
		SELECT AbhiyaanAttendance.PraantID
			,AbhiyaanAttendance.AbhiyaanAttendanceID
			,AbhiyaanAttendance.AbhiyaanParticipantID
			,StaticMaster.Code AS GenderCode
		FROM AbhiyaanAttendance
		INNER JOIN AbhiyaanParticipant ON AbhiyaanParticipant.AbhiyaanParticipantID=AbhiyaanAttendance.AbhiyaanParticipantID
		INNER JOIN StaticMaster ON StaticMaster.PraantID=@I_PraantID AND StaticMaster.StaticID=AbhiyaanParticipant.GenderID
		WHERE AbhiyaanAttendance.GeoUnitID=@iGeoUnitID
			AND AbhiyaanAttendance.AbhiyaanID=@iAbhiyaanID
			AND AbhiyaanAttendance.WorkDate=@I_DateFrom;
	END
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Abhiyaan Vrutta Summary By Geo Unit
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanVruttaSummaryByGeoUnitForApp]
	@iGeoUnitID INT=NULL
	,@iAbhiyaanID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_LevelName NVARCHAR(50);
	DECLARE @I_PraantID INT, @I_LevelIDVibhaag INT, @I_LevelIDBhaag INT, @I_LevelIDNagar INT, @I_LevelIDMandal INT;
	DECLARE @I_LevelIDGraam INT, @I_LevelIDVasti INT;
	SET @I_LevelName=(SELECT LevelName FROM GeoUnitMaster INNER JOIN LevelMaster ON LevelMaster.LevelID=GeoUnitMaster.LevelID
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);

	SET @I_PraantID=(SELECT PraantID FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_LevelIDVibhaag=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Vibhaag');
	SET @I_LevelIDBhaag=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Bhaag');
	SET @I_LevelIDNagar=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Nagar');
	SET @I_LevelIDMandal=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Mandal');
	SET @I_LevelIDGraam=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Graam');
	SET @I_LevelIDVasti=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Vasti');

	/* Get Total Geo Units under given Geo Unit*/
	SELECT GeoUnitMaster.PraantID
		,GeoUnitMaster.LevelID
		,LevelMaster.LevelName
		,COUNT(*) AS TotalCount
	FROM GeoUnitMaster
	INNER JOIN LevelMaster ON LevelMaster.LevelID=GeoUnitMaster.LevelID
	WHERE ((@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID) OR
		(@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID) OR
		(@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID) OR
		(@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID) OR
		(@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID) OR
		(@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID) OR
		(@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID))
	GROUP BY GeoUnitMaster.PraantID, GeoUnitMaster.LevelID, LevelMaster.LevelName;

	/* Get Date-wise summary count of Geo Units, where Abhiyaan is recorded */
	SELECT AbhiyaanVrutta.VruttaDate
		,COUNT(DISTINCT GeoUnitMaster.ParentMahaanagarID) AS RecordedMahaanagarCount
		,COUNT(DISTINCT GeoUnitMaster.ParentVibhaagID) AS RecordedVibhaagCount
		,COUNT(DISTINCT GeoUnitMaster.ParentBhaagID) AS RecordedBhaagCount
		,COUNT(DISTINCT GeoUnitMaster.ParentShaharID) AS RecordedShaharCount
		,COUNT(DISTINCT GeoUnitMaster.ParentNagarID) AS RecordedNagarCount
		,COUNT(DISTINCT GeoUnitMaster.ParentMandalID) AS RecordedMandalCount
		,COUNT(DISTINCT GGraam.GeoUnitID) AS RecordedGraamCount
		,COUNT(DISTINCT GVasti.GeoUnitID) AS RecordedVastiCount
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
	LEFT JOIN GeoUnitMaster GGraam ON GGraam.GeoUnitID=GeoUnitMaster.GeoUnitID AND GGraam.ParentMandalID IS NOT NULL
	LEFT JOIN GeoUnitMaster GVasti ON GVasti.GeoUnitID=GeoUnitMaster.GeoUnitID AND GVasti.ParentMandalID IS NULL
	WHERE ((@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID) OR
		(@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID) OR
		(@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID) OR
		(@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID) OR
		(@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID) OR
		(@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID) OR
		(@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID))
	GROUP BY AbhiyaanVrutta.VruttaDate
	ORDER BY AbhiyaanVrutta.VruttaDate;

	/* Get Summary count of Geo Units for the entire Abhiyaan */
	SELECT MAX(AbhiyaanVrutta.PraantID) AS PraantID
		,COUNT(DISTINCT GeoUnitMaster.ParentMahaanagarID) AS RecordedMahaanagarCount
		,COUNT(DISTINCT GeoUnitMaster.ParentVibhaagID) AS RecordedVibhaagCount
		,COUNT(DISTINCT GeoUnitMaster.ParentBhaagID) AS RecordedBhaagCount
		,COUNT(DISTINCT GeoUnitMaster.ParentShaharID) AS RecordedShaharCount
		,COUNT(DISTINCT GeoUnitMaster.ParentNagarID) AS RecordedNagarCount
		,COUNT(DISTINCT GeoUnitMaster.ParentMandalID) AS RecordedMandalCount
		,COUNT(DISTINCT GGraam.GeoUnitID) AS RecordedGraamCount
		,COUNT(DISTINCT GVasti.GeoUnitID) AS RecordedVastiCount
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
	LEFT JOIN GeoUnitMaster GGraam ON GGraam.GeoUnitID=GeoUnitMaster.GeoUnitID AND GGraam.ParentMandalID IS NOT NULL
	LEFT JOIN GeoUnitMaster GVasti ON GVasti.GeoUnitID=GeoUnitMaster.GeoUnitID AND GVasti.ParentMandalID IS NULL
	WHERE ((@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID) OR
		(@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID) OR
		(@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID) OR
		(@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID) OR
		(@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID) OR
		(@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID) OR
		(@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID));

	/* Get Details of next level Children of the @iGeoUnitID */
	SELECT NLC.PraantID
		,NLC.GeoUnitName
		,SUM(AbhiyaanVrutta.HouseCount) AS HouseCount
		,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS TotalAmount
		/* To be removed later Begin */
		,COUNT(DISTINCT GeoUnitMaster.ParentMandalID) AS TotalMandalCount
		,COUNT(DISTINCT GraamA.ParentMandalID) AS AbhiyaanMandalCount
		,COUNT(DISTINCT GraamM.GeoUnitID) AS TotalGraamCount
		,COUNT(DISTINCT GraamA.GeoUnitID) AS AbhiyaanGraamCount
		,COUNT(DISTINCT VastiM.GeoUnitID) AS TotalVastiCount
		,COUNT(DISTINCT VastiA.GeoUnitID) AS AbhiyaanVastiCount
		/* To be removed later End */

	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-15' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/',
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-15' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan15
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-16' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-16' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan16
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-17' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-17' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan17
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-18' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-18' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan18
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-19' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-19' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan19
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-20' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-20' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan20
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-21' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-21' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan21
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-22' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-22' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan22
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-23' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-23' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan23
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-24' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-24' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan24
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-25' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-25' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan25
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-26' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-26' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan26
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-27' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-27' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan27
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-28' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-28' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan28
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-29' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-29' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan29
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-30' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-30' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan30
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-31' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-31' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan31
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-01' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-01' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb01
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-02' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-02' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb02
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-03' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-03' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb03
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-04' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-04' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb04
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-05' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-05' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb05
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-06' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-06' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb06
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-07' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-07' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb07
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-08' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-08' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb08
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-09' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-09' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb09
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-10' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-10' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb10
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-11' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-11' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb11
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-12' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-12' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb12
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-13' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-13' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb13
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-14' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-14' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb14
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-15' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-15' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb15
	FROM (SELECT PraantID,GeoUnitID,GeoUnitName,DisplaySequence FROM GeoUnitMaster 
	WHERE ((@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDVibhaag) OR
		(@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDVibhaag) OR
		(@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDBhaag) OR
		(@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDNagar) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDNagar) OR
		(@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID AND GeoUnitMaster.LevelID IN (@I_LevelIDVasti,@I_LevelIDMandal)) OR
		(@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID AND GeoUnitMaster.LevelID IN (@I_LevelIDVasti,@I_LevelIDMandal)) OR
		(@I_LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@iGeoUnitID AND GeoUnitMaster.LevelID IN (@I_LevelIDVasti,@I_LevelIDMandal)) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDGraam)))NLC
	INNER JOIN GeoUnitMaster ON (@I_LevelName='Praant' AND GeoUnitMaster.ParentVibhaagID=NLC.GeoUnitID) OR
        (@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentVibhaagID=NLC.GeoUnitID) OR
        (@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentBhaagID=NLC.GeoUnitID) OR
        (@I_LevelName='Bhaag' AND GeoUnitMaster.ParentNagarID=NLC.GeoUnitID) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=NLC.GeoUnitID) OR
		(@I_LevelName='Nagar' AND (GeoUnitMaster.ParentMandalID=NLC.GeoUnitID OR GeoUnitMaster.GeoUnitID=NLC.GeoUnitID)) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.GeoUnitID=NLC.GeoUnitID)
	/* To be removed later Begin */
	LEFT JOIN GeoUnitMaster GraamM ON GraamM.GeoUnitID=GeoUnitMaster.GeoUnitID AND GraamM.LevelID=@I_LevelIDGraam
	LEFT JOIN GeoUnitMaster VastiM ON VastiM.GeoUnitID=GeoUnitMaster.GeoUnitID AND VastiM.LevelID=@I_LevelIDVasti
	/* To be removed later End */

	LEFT JOIN AbhiyaanVrutta ON AbhiyaanVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID AND AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID

	/* To be removed later Begin */
	LEFT JOIN GeoUnitMaster GraamA ON GraamA.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND GraamA.LevelID=@I_LevelIDGraam
	LEFT JOIN GeoUnitMaster VastiA ON VastiA.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND VastiA.LevelID=@I_LevelIDVasti
	/* To be removed later End */

	GROUP BY NLC.PraantID, NLC.GeoUnitName;
	--ORDER BY NLC.DisplaySequence;
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Reset App Data
-- ======================================================
ALTER PROCEDURE [dbo].[spResetDataForApp]
	@iAppUserID INT
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_PraantID INT, @I_Marathi INT, @I_Hindi INT, @I_English INT, @I_PrefLangID INT;
	SET @I_PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakMaster.SwayamsevakID=@iAppUserID);
	SET @I_Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage'
		AND Code='Marathi');
	SET @I_Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage'
		AND Code='Hindi');
	SET @I_English=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage'
		AND Code='English');
	SET @I_PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);

	/* Get All Geo Units for App User */
	SELECT GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.PraantID
        ,(CASE WHEN @I_PrefLangID=@I_Marathi THEN GeoUnitMaster.GeoUnitNameMarathi
		WHEN @I_PrefLangID=@I_Hindi THEN GeoUnitMaster.GeoUnitNameHindi
		ELSE GeoUnitMaster.GeoUnitName END) AS GeoUnitName
        ,GeoUnitMaster.LevelID
        ,GeoLevel.LevelName
        ,GeoUnitMaster.DisplaySequence
        ,GeoUnitMaster.HasGraaminKshetra
        ,GeoUnitMaster.ParentKshetraID
        ,GeoUnitMaster.ParentPraantID
        ,GeoUnitMaster.ParentMahaanagarID
        ,GeoUnitMaster.ParentVibhaagID
        ,GeoUnitMaster.ParentBhaagID
        ,GeoUnitMaster.ParentNagarID
        ,GeoUnitMaster.ParentShaharID
        ,GeoUnitMaster.ParentMandalID
        ,GeoUnitMaster.ParentGraamID
        ,GeoUnitMaster.ParentVastiID        
        ,GeoUnitMaster.ParentUpaNagarID
        ,GeoUnitMaster.ParentAkhilBhaaratiyaID
    FROM GeoUnitMaster WITH(NOLOCK) 
    INNER JOIN LevelMaster GeoLevel WITH(NOLOCK) ON GeoLevel.LevelID=GeoUnitMaster.LevelID
    LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=@iAppUserID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN GeoUnitMaster MyDaayitvaGeoUnit WITH(NOLOCK) ON MyDaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
    WHERE GeoUnitMaster.PraantID=@I_PraantID AND GeoUnitMaster.IsActive=1
		AND ((LevelMaster.LevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Praant' AND GeoUnitMaster.ParentPraantID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Graam' AND GeoUnitMaster.ParentGraamID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='Vasti' AND GeoUnitMaster.ParentVastiID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR (LevelMaster.LevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=SwayamsevakDaayitva.DaayitvaGeoUnitID)
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentKshetraID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentPraantID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentMahaanagarID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentVibhaagID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentBhaagID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentNagarID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentShaharID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentMandalID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentGraamID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentVastiID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentUpaNagarID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.ParentAkhilBhaaratiyaID
			OR GeoUnitMaster.GeoUnitID=MyDaayitvaGeoUnit.GeoUnitID)
        ORDER BY GeoLevel.LevelID DESC, GeoUnitMaster.DisplaySequence;

	SELECT StaticID
		,PraantID
		,EntityType
		,Code
		,(CASE WHEN @I_PrefLangID=@I_Hindi THEN CodeForDisplayHindi
			WHEN @I_PrefLangID=@I_Marathi THEN CodeForDisplayMarathi
			ELSE CodeForDisplay END) AS CodeForDisplay
		,DisplaySequence
	FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID
		AND IsActive=1;
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Reset App Password
-- ======================================================
ALTER PROCEDURE [dbo].[spResetAppPassword]
	@iSwayamsevakID INT
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

	UPDATE SwayamsevakMaster SET
		AppPassword='abcd'
		,IsFirstLogin=1
		,ModifiedDate=GETDATE()
	WHERE SwayamsevakID=@iSwayamsevakID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Swayamsevaks for Report
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevaksForWebReport]
	@iLevelName NVARCHAR(50)=NULL
	,@iGeoUnitID INT=NULL
    ,@iPraantID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	SELECT ISNULL(ParentMahaanagar.GeoUnitName,'') AS MahaNagar,
		ISNULL(ParentVibhaag.GeoUnitName,'') AS Vibhaag,
		ISNULL(ParentBhaag.GeoUnitName,'') AS Bhaag,
		ISNULL(ParentNagar.GeoUnitName,'') AS Nagar,
		ISNULL(ParentUpaNagar.GeoUnitName,'') AS UpaNagar,
		ISNULL(ParentShahar.GeoUnitName,'') AS Shahar,
		ISNULL(ParentMandal.GeoUnitName,'') AS Mandal,
		ISNULL(GeoUnitMaster.GeoUnitName,'') AS 'Niwas Vasti/Graam',
		ISNULL(SwayamsevakMaster.FullName,'') AS FullName,
		ISNULL(SwayamsevakMaster.MobileNumber,'')AS MobileNumber,
		ISNULL(SwayamsevakMaster.Email,'')AS Email,
        ISNULL(PrefLanguage.CodeForDisplay,'') AS 'Preferred Language',
		ISNULL(daayitvaFor.CodeForDisplay,'') AS 'Daayitva For',
        CONCAT(DaayitvaGeoUnit.GeoUnitName,'-',LevelMaster.LevelName,'-',DaayitvaMaster.DaayitvaName) AS Daayitva
	FROM SwayamsevakMaster WITH(NOLOCK) 
	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
	INNER jOIN GeoUnitMaster WITH(NOLOCK) ON (SwayamsevakMaster.LinkedGeoUnitID=GeoUnitMaster.GeoUnitID OR
		SwayamsevakMaster.LinkedShaakhaaID=GeoUnitMaster.GeoUnitID)
	LEFT JOIN GeoUnitMaster ParentMahaanagar WITH(NOLOCK) ON ParentMahaanagar.GeoUnitID=GeoUnitMaster.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster ParentVibhaag WITH(NOLOCK) ON ParentVibhaag.GeoUnitID=GeoUnitMaster.ParentVibhaagID
	LEFT JOIN GeoUnitMaster ParentBhaag WITH(NOLOCK) ON ParentBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
	LEFT JOIN GeoUnitMaster ParentNagar WITH(NOLOCK) ON ParentNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
	LEFT JOIN GeoUnitMaster ParentUpaNagar WITH(NOLOCK) ON ParentUpaNagar.GeoUnitID=GeoUnitMaster.ParentUpaNagarID
	LEFT JOIN GeoUnitMaster ParentShahar WITH(NOLOCK) ON ParentShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
	LEFT JOIN GeoUnitMaster ParentMandal WITH(NOLOCK) ON ParentMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
	LEFT JOIN GeoUnitMaster ParentGraam WITH(NOLOCK) ON ParentGraam.GeoUnitID=GeoUnitMaster.ParentGraamID
	LEFT JOIN GeoUnitMaster ParentVasti WITH(NOLOCK) ON ParentVasti.GeoUnitID=GeoUnitMaster.ParentVastiID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.EntityType='PreferredLanguage'
		AND PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
		AND PrefLanguage.IsActive=1
	LEFT JOIN StaticMaster bloodGrp WITH(NOLOCK) ON bloodGrp.EntityType='BloodGroup'
		AND bloodGrp.StaticID=SwayamsevakOtherInfo.BloodGroupID
		AND bloodGrp.IsActive=1
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GeoUnitMaster DaayitvaGeoUnit WITH(NOLOCK) ON DaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
		AND DaayitvaGeoUnit.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
	LEFT JOIN StaticMaster daayitvaFor WITH(NOLOCK) ON daayitvaFor.EntityType='DaayitvaFor'
		AND daayitvaFor.StaticID=DaayitvaMaster.DaayitvaForID
		AND daayitvaFor.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID
		AND GatividhiMaster.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID
		AND AayaamMaster.IsActive=1
	WHERE GeoUnitMaster.PraantID=@iPraantID AND GeoUnitMaster.IsActive=1 
	   AND (
			   (@iLevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@iGeoUnitID)
			OR (@iLevelName='Graam' AND GeoUnitMaster.ParentGraamID=@iGeoUnitID)
			OR (@iLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@iLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@iLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@iLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)
			OR (@iLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@iLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)					
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID
        );
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Abhiyaan Vrutta Summary by Geo Unit
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanVruttaSummaryByGeoUnitForWeb]
	@iGeoUnitID INT=NULL
	,@iAbhiyaanID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_LevelName NVARCHAR(50);
	DECLARE @I_PraantID INT, @I_LevelIDBhaag INT, @I_LevelIDNagar INT, @I_LevelIDMandal INT, @I_LevelIDGraam INT, @I_LevelIDVasti INT;
	SET @I_LevelName=(SELECT LevelName FROM GeoUnitMaster INNER JOIN LevelMaster ON LevelMaster.LevelID=GeoUnitMaster.LevelID
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);

	SET @I_PraantID=(SELECT PraantID FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
    SET @I_LevelIDBhaag=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Bhaag');
	SET @I_LevelIDNagar=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Nagar');
	SET @I_LevelIDMandal=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Mandal');
	SET @I_LevelIDGraam=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Graam');
	SET @I_LevelIDVasti=(SELECT LevelID FROM LevelMaster WHERE PraantID=@I_PraantID AND LevelName='Vasti');

	/* Get Details of next level Children of the @iGeoUnitID */
	SELECT 
		NLC.GeoUnitName AS 'GeoUnit Name'
		,ISNULL(SUM(AbhiyaanVrutta.HouseCount),0) AS 'Samparkit Homes'
		,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS TotalAmount
		/* To be removed later Begin 
		,COUNT(DISTINCT GeoUnitMaster.ParentMandalID) AS TotalMandalCount
		,COUNT(DISTINCT GraamA.ParentMandalID) AS AbhiyaanMandalCount
		,COUNT(DISTINCT GraamM.GeoUnitID) AS TotalGraamCount
		,COUNT(DISTINCT GraamA.GeoUnitID) AS AbhiyaanGraamCount
		,COUNT(DISTINCT VastiM.GeoUnitID) AS TotalVastiCount
		,COUNT(DISTINCT VastiA.GeoUnitID) AS AbhiyaanVastiCount
		 To be removed later End */

	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-15' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/',
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-15' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan15
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-16' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-16' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan16
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-17' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-17' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan17
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-18' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-18' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan18
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-19' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-19' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan19
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-20' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-20' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan20
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-21' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-21' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan21
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-22' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-22' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan22
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-23' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-23' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan23
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-24' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-24' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan24
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-25' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-25' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan25
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-26' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-26' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan26
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-27' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-27' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan27
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-28' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-28' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan28
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-29' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-29' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan29
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-30' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-30' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan30
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-31' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-01-31' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Jan31
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-01' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-01' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb01
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-02' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-02' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb02
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-03' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-03' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb03
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-04' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-04' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb04
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-05' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-05' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb05
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-06' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-06' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb06
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-07' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-07' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb07
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-08' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-08' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb08
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-09' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-09' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb09
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-10' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-10' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb10
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-11' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-11' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb11
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-12' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-12' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb12
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-13' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-13' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb13
	        ,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-14' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-14' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb14
        	,CONCAT(CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-15' THEN AbhiyaanVrutta.HouseCount ELSE 0 END)),'/', 
			CONVERT(NVARCHAR,SUM(CASE WHEN VruttaDate='2021-02-15' THEN ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) 
				+ ISNULL(AbhiyaanVrutta.ChqAmount,0) ELSE 0 END))) AS Feb15
	FROM (SELECT PraantID,GeoUnitID,GeoUnitName,DisplaySequence FROM GeoUnitMaster 
	WHERE ((@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDBhaag) OR
		(@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDNagar) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDNagar) OR
		(@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID AND GeoUnitMaster.LevelID IN (@I_LevelIDVasti,@I_LevelIDMandal)) OR
		(@I_LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDVasti) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID AND GeoUnitMaster.LevelID=@I_LevelIDGraam)))NLC
	INNER JOIN GeoUnitMaster ON (@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentBhaagID=NLC.GeoUnitID) OR
		(@I_LevelName='Bhaag' AND GeoUnitMaster.ParentNagarID=NLC.GeoUnitID) OR
		(@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=NLC.GeoUnitID) OR
		(@I_LevelName='Nagar' AND (GeoUnitMaster.ParentMandalID=NLC.GeoUnitID OR GeoUnitMaster.GeoUnitID=NLC.GeoUnitID)) OR
		(@I_LevelName='Mandal' AND GeoUnitMaster.GeoUnitID=NLC.GeoUnitID)
	/* To be removed later Begin */
	LEFT JOIN GeoUnitMaster GraamM ON GraamM.GeoUnitID=GeoUnitMaster.GeoUnitID AND GraamM.LevelID=@I_LevelIDGraam
	LEFT JOIN GeoUnitMaster VastiM ON VastiM.GeoUnitID=GeoUnitMaster.GeoUnitID AND VastiM.LevelID=@I_LevelIDVasti
	/* To be removed later End */

	LEFT JOIN AbhiyaanVrutta ON AbhiyaanVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID AND AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID

	/* To be removed later Begin */
	LEFT JOIN GeoUnitMaster GraamA ON GraamA.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND GraamA.LevelID=@I_LevelIDGraam
	LEFT JOIN GeoUnitMaster VastiA ON VastiA.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND VastiA.LevelID=@I_LevelIDVasti
	/* To be removed later End */

	GROUP BY NLC.GeoUnitName;
	--ORDER BY NLC.DisplaySequence;
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Abhiyaan Vrutta by Geo Unit
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanVruttaByGeoUnitForWeb]
	@iGeoUnitID INT=NULL
	,@iAbhiyaanID INT=NULL
	,@iVruttaDateFrom NVARCHAR(10)=NULL
	,@iVruttaDateTo NVARCHAR(10)=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_LevelName NVARCHAR(20); 
	DECLARE @I_GeoUnitName NVARCHAR(250);
	DECLARE @I_PraantID INT, @I_LevelID INT, @I_GenderIDMale INT, @I_GenderIDFemale INT;
	DECLARE @I_DateFrom DATETIME, @I_DateTo DATETIME;

	SET @I_PraantID=(SELECT PraantID FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_LevelID=(SELECT LevelID FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_LevelName=(SELECT LevelName FROM LevelMaster WHERE LevelID=@I_LevelID);
	SET @I_GeoUnitName=(SELECT GeoUnitName FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);
	SET @I_GenderIDMale=(SELECT StaticID FROM StaticMaster WHERE PraantID=@I_PraantID AND EntityType='Gender' AND Code='Male');
	SET @I_GenderIDFemale=(SELECT StaticID FROM StaticMaster WHERE PraantID=@I_PraantID AND EntityType='Gender' AND Code='Female');

	IF ISNULL(@iVruttaDateFrom,'')=''
		SET @I_DateFrom=(SELECT StartDate FROM AbhiyaanMaster WHERE AbhiyaanID=@iAbhiyaanID);
	ELSE
		SET @I_DateFrom=CONVERT(DATE,CONCAT(SUBSTRING(@iVruttaDateFrom,7,4), '-',
			SUBSTRING(@iVruttaDateFrom,4,2), '-', SUBSTRING(@iVruttaDateFrom,1,2)));

	IF ISNULL(@iVruttaDateTo,'')=''
		SET @I_DateTo=NULL;
	ELSE 
		SET @I_DateTo=CONVERT(DATE,CONCAT(SUBSTRING(@iVruttaDateTo,7,4), '-',
			SUBSTRING(@iVruttaDateTo,4,2), '-', SUBSTRING(@iVruttaDateTo,1,2)));

	/* AbhiyaanVrutta Date-wise details */
	SELECT FORMAT(AbhiyaanVrutta.VruttaDate, 'dd-MM-yyyy') AS 'VruttaDate'
		,@I_GeoUnitName AS 'GeoUnit Name'
		,(SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0)) + SUM(ISNULL(AbhiyaanVrutta.CashOnRcpt,0)) + 
        SUM(ISNULL(AbhiyaanVrutta.ChqAmount,0))) AS 'Total'
		,SUM(ISNULL(AbhiyaanVrutta.HouseCount,0)) AS 'Samparkit Homes Count'
        ,CONCAT(CONVERT(NVARCHAR,SUM(ISNULL(XX.MenCount,0))),'/',CONVERT(NVARCHAR,SUM(ISNULL(XX.WomenCount,0))),'/',
			CONVERT(NVARCHAR,(SUM(ISNULL(XX.MenCount,0))+SUM(ISNULL(XX.WomenCount,0))))) AS 'Men/Women/Total'
		,SUM(ISNULL(AbhiyaanVrutta.C1,0)) AS '₹ 10'
		,SUM(ISNULL(AbhiyaanVrutta.C2,0)) AS '₹ 100'
		,SUM(ISNULL(AbhiyaanVrutta.C3,0)) AS '₹ 1000'
		,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0)) AS 'Coupon Cash Total'
        ,CONCAT(CONVERT(NVARCHAR,SUM(ISNULL(AbhiyaanVrutta.CashRcptCount,0))),'/',
			CONVERT(NVARCHAR,SUM(ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'/',
			CONVERT(NVARCHAR,SUM(ISNULL(AbhiyaanVrutta.CashRcptCount,0)) + 
			SUM(ISNULL(AbhiyaanVrutta.ChqRcptCount,0)))) AS 'Rcpt Count: Cash/Chq./Total'
		,SUM(ISNULL(AbhiyaanVrutta.CashOnRcpt,0)) AS 'Cash In Receipt'
		,SUM(ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS 'Cheque Amount'
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
	LEFT JOIN (SELECT AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate
			,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@I_GenderIDMale THEN 1 ELSE 0 END) AS MenCount
			,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@I_GenderIDFemale THEN 1 ELSE 0 END) AS WomenCount
		FROM AbhiyaanAttendance 
		INNER JOIN AbhiyaanParticipant ON AbhiyaanParticipant.AbhiyaanParticipantID=AbhiyaanAttendance.AbhiyaanParticipantID 
		WHERE AbhiyaanAttendance.IsPresent=1 AND AbhiyaanAttendance.AbhiyaanID=@iAbhiyaanID
		GROUP BY AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate) XX 
		ON XX.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND XX.WorkDate=AbhiyaanVrutta.VruttaDate
	WHERE AbhiyaanVrutta.AbhiyaanID=@iAbhiyaanID
		AND AbhiyaanVrutta.VruttaDate>=@I_DateFrom
		AND (AbhiyaanVrutta.VruttaDate<=@I_DateTo OR @I_DateTo IS NULL)
		AND ((@I_LevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@iGeoUnitID)
			OR (@I_LevelName='Praant' AND GeoUnitMaster.ParentPraantID=@iGeoUnitID)
			OR (@I_LevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@iGeoUnitID)
			OR (@I_LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)
			OR (@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@I_LevelName='Graam' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID)
			OR (@I_LevelName='Vasti' AND GeoUnitMaster.GeoUnitID=@iGeoUnitID))
			
	GROUP BY AbhiyaanVrutta.VruttaDate;
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Vishesh Vyakti for Web
-- ======================================================
ALTER PROCEDURE [dbo].[spGetVisheshVyaktiGridForWeb]
	@iGeoUnitID INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LevelID INT, @LevelName NVARCHAR(30);
    SET @LevelID = (Select LevelID From GeoUnitMaster WHERE GeoUnitID = @iGeoUnitID);
    SET @LevelName = (Select LevelName From LevelMaster WHERE LevelID = @LevelID);

	SELECT VisheshVyaktiName AS 'Vishesh Vyakti Name'
	,ISNULL(ParentMahaanagar.GeoUnitName,'') AS MahaNagar
	,ISNULL(ParentVibhaag.GeoUnitName,'') AS Vibhaag
	,ISNULL(ParentBhaag.GeoUnitName,'') AS Bhaag
	,ISNULL(ParentNagar.GeoUnitName,'') AS Nagar
	,ISNULL(ParentShahar.GeoUnitName,'') AS Shahar
	,ISNULL(ParentMandal.GeoUnitName,'') AS Mandal
	,ISNULL(GeoUnitMaster.GeoUnitName,'') AS 'Vasti/Graam'
	,StaticMaster.CodeForDisplay AS 'Category'
    ,MobileNumber AS 'Mobile Number'
    ,OtherCategoryCode AS 'Other Category'
    ,Remark 
FROM VisheshVyaktiMaster
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=VisheshVyaktiMaster.GeoUnitID
    LEFT JOIN GeoUnitMaster ParentMahaanagar ON ParentMahaanagar.GeoUnitID=GeoUnitMaster.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster ParentVibhaag ON ParentVibhaag.GeoUnitID=GeoUnitMaster.ParentVibhaagID
	LEFT JOIN GeoUnitMaster ParentBhaag ON ParentBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
	LEFT JOIN GeoUnitMaster ParentNagar ON ParentNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
	LEFT JOIN GeoUnitMaster ParentShahar ON ParentShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
	LEFT JOIN GeoUnitMaster ParentMandal ON ParentMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
	LEFT JOIN GeoUnitMaster ParentGraam ON ParentGraam.GeoUnitID=GeoUnitMaster.ParentGraamID
	LEFT JOIN GeoUnitMaster ParentVasti ON ParentVasti.GeoUnitID=GeoUnitMaster.ParentVastiID
    LEFT JOIN StaticMaster ON StaticMaster.StaticID = VisheshVyaktiCategoryID AND StaticMaster.EntityType = 'VisheshVyaktiCategory'
WHERE  ((@LevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@iGeoUnitID)
			OR (@LevelName='Graam' AND GeoUnitMaster.ParentGraamID=@iGeoUnitID)
			OR (@LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)					
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID
        )
 ORDER BY ParentMahaanagar.GeoUnitName,ParentVibhaag.GeoUnitName,ParentBhaag.GeoUnitName,
    ParentNagar.GeoUnitName,ParentShahar.GeoUnitName,ParentMandal.GeoUnitName,GeoUnitMaster.GeoUnitName,VisheshVyaktiName;
                        
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Vishesh Vyakti for Web
-- ======================================================
ALTER PROCEDURE [dbo].[spGetGeoUnitsReportForWeb]
	@iGeoUnitID INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @LevelID INT, @LevelName NVARCHAR(30);
    SET @LevelID = (Select LevelID From GeoUnitMaster WITH(NOLOCK) WHERE GeoUnitID = @iGeoUnitID);
    SET @LevelName = (Select LevelName From LevelMaster WITH(NOLOCK) WHERE LevelID = @LevelID);

	SELECT 
	 ISNULL(ParentMahaanagar.GeoUnitName,'') AS MahaNagar
	,IIF(LevelMaster.LevelName = 'Vibhaag',GeoUnitMaster.GeoUnitName,ISNULL(ParentVibhaag.GeoUnitName,'')) AS Vibhaag
	,IIF(LevelMaster.LevelName = 'Bhaag',GeoUnitMaster.GeoUnitName,ISNULL(ParentBhaag.GeoUnitName,'')) AS Bhaag
	,IIF(LevelMaster.LevelName = 'Nagar',GeoUnitMaster.GeoUnitName,ISNULL(ParentNagar.GeoUnitName,'')) AS Nagar
	,IIF(LevelMaster.LevelName = 'UpaNagar',GeoUnitMaster.GeoUnitName,ISNULL(ParentUpaNagar.GeoUnitName,'')) AS UpaNagar
	,IIF(LevelMaster.LevelName = 'Shahar',GeoUnitMaster.GeoUnitName,ISNULL(ParentShahar.GeoUnitName,'')) AS Shahar
	,IIF(LevelMaster.LevelName = 'Mandal',GeoUnitMaster.GeoUnitName,ISNULL(ParentMandal.GeoUnitName,'')) AS Mandal
	,IIF((LevelMaster.LevelName = 'Graam' OR LevelMaster.LevelName = 'Vasti'),GeoUnitMaster.GeoUnitName,'') AS 'Vasti/Graam'
FROM  GeoUnitMaster WITH(NOLOCK) 
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID = GeoUnitMaster.LevelID
	LEFT JOIN GeoUnitMaster ParentMahaanagar WITH(NOLOCK) ON ParentMahaanagar.GeoUnitID=GeoUnitMaster.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster ParentVibhaag WITH(NOLOCK) ON ParentVibhaag.GeoUnitID=GeoUnitMaster.ParentVibhaagID
	LEFT JOIN GeoUnitMaster ParentBhaag WITH(NOLOCK) ON ParentBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
	LEFT JOIN GeoUnitMaster ParentNagar WITH(NOLOCK) ON ParentNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
	LEFT JOIN GeoUnitMaster ParentUpaNagar WITH(NOLOCK) ON ParentUpaNagar.GeoUnitID=GeoUnitMaster.ParentUpaNagarID
	LEFT JOIN GeoUnitMaster ParentShahar WITH(NOLOCK) ON ParentShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
	LEFT JOIN GeoUnitMaster ParentMandal WITH(NOLOCK) ON ParentMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
	LEFT JOIN GeoUnitMaster ParentGraam WITH(NOLOCK) ON ParentGraam.GeoUnitID=GeoUnitMaster.ParentGraamID
	LEFT JOIN GeoUnitMaster ParentVasti WITH(NOLOCK) ON ParentVasti.GeoUnitID=GeoUnitMaster.ParentVastiID
WHERE  ((@LevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@iGeoUnitID)
			OR (@LevelName='Graam' AND GeoUnitMaster.ParentGraamID=@iGeoUnitID)
			OR (@LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@LevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@iGeoUnitID)
			OR (@LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)					
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID
        )
 ORDER BY ParentMahaanagar.DisplaySequence,ParentVibhaag.DisplaySequence,ParentBhaag.DisplaySequence,
    ParentNagar.DisplaySequence,ParentShahar.DisplaySequence,ParentMandal.DisplaySequence,GeoUnitMaster.DisplaySequence;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Sangha Prerit Sansthaa
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSanghaPreritSansthaaListForApp]
	@iAppUserID INT
	,@iPraantID INT =NULL
	,@iSansthaaID INT=NULL
	,@iSansthaaName NVARCHAR(50) =NULL
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @PrefLangID INT, @Marathi INT, @Hindi INT
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);

	SELECT SanghaPreritSansthaaID
		,PraantID
		--,SansthaaName
		,(CASE WHEN @PrefLangID=@Hindi THEN SanghaPreritSansthaa.SansthaaNameHindi
				WHEN @PrefLangID=@Marathi THEN SanghaPreritSansthaa.SansthaaNameMarathi
				ELSE SanghaPreritSansthaa.SansthaaName END) AS SansthaaName
	FROM SanghaPreritSansthaa WITH(NOLOCK)
	WHERE (PraantID=@iPraantID OR @iPraantID IS NULL)
		AND (SanghaPreritSansthaaID=@iSansthaaID OR @iSansthaaID IS NULL)
		AND (SansthaaName=@iSansthaaName OR SansthaaNameHindi=@iSansthaaName 
			OR SansthaaNameMarathi=@iSansthaaName
			OR @iSansthaaName IS NULL);


END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Events List for App
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEventListForApp]
	@iEventID INT=NULL
	,@iAppUserID INT=NULL
	,@iEventName NVARCHAR(100)=NULL
	,@iFromDateStr NVARCHAR(10)=NULL
	,@iToDateStr NVARCHAR(10)=NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @I_PraantID INT, @I_PrefLangID INT, @I_Marathi INT, @I_Hindi INT;
	DECLARE @I_FromDate DATE, @I_ToDate DATE;
	SET @I_PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @I_PrefLangID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @I_Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @I_Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='Hindi');

	IF ISNULL(@iFromDateStr,'')=''
		SET @I_FromDate=NULL;
	ELSE
		/* @iFromDateStr should be in DD-MM-YYYY format */
		SET @I_FromDate=CONVERT(DATE,CONCAT(SUBSTRING(@iFromDateStr,7,4), '-', SUBSTRING(@iFromDateStr,4,2), '-', SUBSTRING(@iFromDateStr,1,2)));

	IF ISNULL(@iToDateStr,'')=''
		SET @I_ToDate=NULL;
	ELSE
		/* @iToDateStr should be in DD-MM-YYYY format */
		SET @I_ToDate=CONVERT(DATE,CONCAT(SUBSTRING(@iToDateStr,7,4), '-', SUBSTRING(@iToDateStr,4,2), '-', SUBSTRING(@iToDateStr,1,2)));

	SELECT DISTINCT EventMaster.EventID
		,EventMaster.PraantID
		,EventMaster.EventName
	        ,EventMaster.OwnerSwayamsevakID
		,Owner.FullName AS OwnerSwayamsevakName
		,Owner.MobileNumber AS OwnerSwayamsevakMobileNumber
		,EventMaster.EventTypeID
		,(CASE WHEN @I_PrefLangID=@I_Hindi THEN EventType.CodeForDisplayHindi
			WHEN @I_PrefLangID=@I_Marathi THEN EventType.CodeForDisplayMarathi
			ELSE EventType.CodeForDisplay END) AS EventTypeCode
		,EventMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName
		,EventMaster.FromDate
		,EventMaster.ToDate
		,EventMaster.FromTimeStr
		,EventMaster.ToTimeStr
		,EventMaster.Venue
		,EventMaster.PreparationDetail
		,EventMaster.Description
	FROM EventMaster WITH(NOLOCK) 
	INNER JOIN SwayamsevakMaster Owner WITH(NOLOCK) ON Owner.SwayamsevakID=EventMaster.OwnerSwayamsevakID
	LEFT JOIN StaticMaster EventType WITH(NOLOCK) ON EventType.StaticID=EventMaster.EventTypeID AND EventType.EntityType='EventType'
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=EventMaster.GeoUnitID
	WHERE (EventMaster.EventID=@iEventID OR @iEventID IS NULL) 
		AND (EventMaster.EventName LIKE CONCAT('%',@iEventName,'%') OR ISNULL(@iEventName,'')='')
		AND (@I_FromDate IS NULL OR @I_FromDate<=EventMaster.ToDate)
		AND (@I_ToDate IS NULL OR @I_ToDate>=EventMaster.FromDate)
		AND (EventMaster.OwnerSwayamsevakID=@iAppUserID OR 
			EXISTS(SELECT 1 FROM EventApekshitSwayamsevak EAS WHERE EAS.EventID=EventMaster.EventID AND EAS.SwayamsevakID=@iAppUserID
				AND (EAS.IsSharing=1 OR @iEventID IS NOT NULL) AND EAS.IsActive=1))
		AND EventMaster.IsActive=1
	ORDER BY EventMaster.FromDate;


END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save Event Data
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveEventDataForApp]
	@iEventID INT 
	,@iPraantID INT
	,@iEventName NVARCHAR(50)=NULL
	,@iOwnerSwayamsevakID INT
	,@iEventTypeID INT
    	,@iGeoUnitID INT 
	,@iFromDateStr NVARCHAR(50)=NULL
	,@iToDateStr NVARCHAR(50)=NULL
	,@iFromTimeStr NVARCHAR(50) =NULL
	,@iToTimeStr NVARCHAR(20) =NULL
	,@iVenue NVARCHAR(20) =NULL
	,@iPreparationDetail NVARCHAR(20) =NULL
	,@iDescription NVARCHAR(50) =NULL
	,@iModifiedBy INT
	,@oEventID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_FromDate DATE, @I_ToDate DATE;
	BEGIN TRY

	SET @oEventID=@iEventID;
    
	IF ISNULL(@iFromDateStr,'')=''
		SET @I_FromDate=NULL;
	ELSE
		/* @iFromDateStr should be in DD-MM-YYYY format */
		SET @I_FromDate=CONVERT(DATE,CONCAT(SUBSTRING(@iFromDateStr,7,4), '-', SUBSTRING(@iFromDateStr,4,2), '-', SUBSTRING(@iFromDateStr,1,2)));

	IF ISNULL(@iToDateStr,'')=''
		SET @I_ToDate=NULL;
	ELSE
		/* @iToDateStr should be in DD-MM-YYYY format */
		SET @I_ToDate=CONVERT(DATE,CONCAT(SUBSTRING(@iToDateStr,7,4), '-', SUBSTRING(@iToDateStr,4,2), '-', SUBSTRING(@iToDateStr,1,2)));

	IF EXISTS(SELECT 1 FROM EventMaster WITH(NOLOCK) WHERE EventID=@iEventID)
	BEGIN
		UPDATE EventMaster SET
			EventName=@iEventName
			,EventTypeID=@iEventTypeID
			,GeoUnitID=@iGeoUnitID
			,FromDate=@I_FromDate
			,ToDate=@I_ToDate
			,FromTimeStr=@iFromTimeStr
			,ToTimeStr=@iToTimeStr
			,Venue=@iVenue
			,PreparationDetail=@iPreparationDetail
			,Description=@iDescription
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE EventID=@iEventID;

		/* Update existing SwayamsevakCalendar */
		UPDATE SwayamsevakCalendar SET
			FromDate=@I_FromDate
			,ToDate=@I_ToDate
			,FromTimeStr=@iFromTimeStr
			,ToTimeStr=@iToTimeStr
			,Description=@iDescription
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE EventID=@iEventID
			AND (FromDate!=@I_FromDate OR ToDate!=@I_ToDate OR FromTimeStr!=@iFromTimeStr
				OR ToTimeStr!=@iToTimeStr OR Description!=@iDescription);

		/* Insert, if does not exist */
		INSERT INTO SwayamsevakCalendar(
			PraantID
			,SwayamsevakID
			,FromDate
			,ToDate
			,FromTimeStr
			,ToTimeStr
			,EventID
			,Description
			,ModifiedBy)
		SELECT @iPraantID
			,EventApekshitSwayamsevak.SwayamsevakID
			,@I_FromDate
			,@I_ToDate
			,@iFromTimeStr
			,@iToTimeStr
			,@iEventID
			,@iDescription
			,@iModifiedBy
		FROM EventApekshitSwayamsevak
		INNER JOIN SwayamsevakMaster ON SwayamsevakMaster.SwayamsevakID=EventApekshitSwayamsevak.SwayamsevakID
			AND SwayamsevakMaster.CanUseApp=1
		WHERE EventApekshitSwayamsevak.EventID=@iEventID
			AND EventApekshitSwayamsevak.IsActive=1
			AND NOT EXISTS(SELECT 1 FROM SwayamsevakCalendar WHERE SwayamsevakCalendar.EventID=@iEventID 
				AND SwayamsevakCalendar.SwayamsevakID=EventApekshitSwayamsevak.SwayamsevakID
				AND SwayamsevakCalendar.IsActive=1);

		/* Create Calendar for the Owner, if not exists */
		IF NOT EXISTS(SELECT 1 FROM SwayamsevakCalendar WITH(NOLOCK) WHERE SwayamsevakCalendar.EventID=@iEventID
			AND SwayamsevakCalendar.SwayamsevakID=@iOwnerSwayamsevakID AND SwayamsevakCalendar.IsActive=1)
		BEGIN
			INSERT INTO SwayamsevakCalendar(
				PraantID
				,SwayamsevakID
				,FromDate
				,ToDate
				,FromTimeStr
				,ToTimeStr
				,EventID
				,Description
				,ModifiedBy)
			VALUES(
				@iPraantID
				,@iOwnerSwayamsevakID
				,@I_FromDate
				,@I_ToDate
				,@iFromTimeStr
				,@iToTimeStr
				,@iEventID
				,@iDescription
				,@iModifiedBy);
		END

		/* Create Event related Vrutta Sankalan records, if not available already */
		INSERT INTO EventVrutta(
			PraantID
			,EventID
			,BinduTitle
			,ModifiedBy)
		SELECT @iPraantID
			,@iEventID
			,DefaultVruttaSankalanBindu.BinduTitle
			,@iModifiedBy
		FROM DefaultVruttaSankalanBindu
		WHERE DefaultVruttaSankalanBindu.EventTypeID=@iEventTypeID
			AND DefaultVruttaSankalanBindu.IsActive=1
			AND NOT EXISTS(SELECT 1 FROM EventVrutta WHERE EventVrutta.EventID=@iEventID
				AND EventVrutta.BinduTitle=DefaultVruttaSankalanBindu.BinduTitle);
	END
	ELSE
	BEGIN
		INSERT INTO EventMaster(
			PraantID
			,EventName
			,OwnerSwayamsevakID
			,EventTypeID
			,GeoUnitID
			,FromDate
			,ToDate
			,FromTimeStr
			,ToTimeStr
			,Venue
			,PreparationDetail
			,Description
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iEventName
			,@iOwnerSwayamsevakID
			,@iEventTypeID
			,@iGeoUnitID
			,@I_FromDate
			,@I_ToDate
			,@iFromTimeStr
			,@iToTimeStr
			,@iVenue
			,@iPreparationDetail
			,@iDescription
			,@iModifiedBy);

		SET @oEventID=SCOPE_IDENTITY();

		/* Create Calendar for the Owner */
		INSERT INTO SwayamsevakCalendar(
			PraantID
			,SwayamsevakID
			,FromDate
			,ToDate
			,FromTimeStr
			,ToTimeStr
			,EventID
			,Description
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iOwnerSwayamsevakID
			,@I_FromDate
			,@I_ToDate
			,@iFromTimeStr
			,@iToTimeStr
			,@oEventID
			,@iDescription
			,@iModifiedBy);

		/* Create Event related Vrutta Sankalan records */
		INSERT INTO EventVrutta(
			PraantID
			,EventID
			,BinduTitle
			,ModifiedBy)
		SELECT @iPraantID
			,@oEventID
			,DefaultVruttaSankalanBindu.BinduTitle
			,@iModifiedBy
		FROM DefaultVruttaSankalanBindu
		WHERE DefaultVruttaSankalanBindu.EventTypeID=@iEventTypeID
			AND DefaultVruttaSankalanBindu.IsActive=1;

	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Swayamsevak Calendar
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakCalendarForApp]
	@iSwayamsevakCalendarID INT=NULL
	,@iSwayamsevakID INT=NULL
	,@iCalendarMonth INT=NULL
	,@iCalendarYear INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT SwayamsevakCalendar.SwayamsevakCalendarID
		,SwayamsevakCalendar.PraantID
		,SwayamsevakCalendar.SwayamsevakID
		,SwayamsevakCalendar.EventID
		,EventMaster.EventName
		,SwayamsevakCalendar.FromDate
		,SwayamsevakCalendar.ToDate
		,SwayamsevakCalendar.FromTimeStr
		,SwayamsevakCalendar.ToTimeStr
		,SwayamsevakCalendar.Description
		,EventMaster.OwnerSwayamsevakID AS EventOwnerSwayamsevakID
	FROM SwayamsevakCalendar WITH(NOLOCK) 
	LEFT JOIN EventMaster WITH(NOLOCK) ON EventMaster.EventID=SwayamsevakCalendar.EventID
	WHERE (SwayamsevakCalendar.SwayamsevakCalendarID=@iSwayamsevakCalendarID OR @iSwayamsevakCalendarID IS NULL) 
		AND (SwayamsevakCalendar.SwayamsevakID=@iSwayamsevakID OR @iSwayamsevakID IS NULL)
		AND (@iCalendarMonth IS NULL OR @iCalendarYear IS NULL 
			OR (MONTH(SwayamsevakCalendar.FromDate)=@iCalendarMonth AND YEAR(SwayamsevakCalendar.FromDate)=@iCalendarYear)
			OR (MONTH(SwayamsevakCalendar.ToDate)=@iCalendarMonth AND YEAR(SwayamsevakCalendar.ToDate)=@iCalendarYear))
	ORDER BY SwayamsevakCalendar.FromDate;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Event Apekshit List
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEventApekshitListForApp]
	@iEventID INT=NULL
	,@iSwayamsevakID INT=NULL
	,@iApekshitOrSharing NVARCHAR(20)=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT EventApekshitSwayamsevak.EventApekshitSwayamsevakID
		,EventApekshitSwayamsevak.PraantID
		,EventApekshitSwayamsevak.EventID
		,EventMaster.EventName
		,EventApekshitSwayamsevak.SwayamsevakID
		,SwayamsevakMaster.FullName AS SwayamsevakName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,EventApekshitSwayamsevak.IsSharing
		,EventApekshitSwayamsevak.IsApekshit
		,EventApekshitSwayamsevak.IsPresent
	FROM EventApekshitSwayamsevak WITH(NOLOCK) 
	INNER JOIN EventMaster WITH(NOLOCK) ON EventMaster.EventID=EventApekshitSwayamsevak.EventID
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=EventApekshitSwayamsevak.SwayamsevakID
	WHERE (EventApekshitSwayamsevak.SwayamsevakID=@iSwayamsevakID OR @iSwayamsevakID IS NULL)
		AND (EventApekshitSwayamsevak.EventID=@iEventID OR @iEventID IS NULL)
		AND ((@iApekshitOrSharing='Apekshit' AND ISNULL(EventApekshitSwayamsevak.IsApekshit,0)=1) 
			OR (@iApekshitOrSharing='Sharing' AND ISNULL(EventApekshitSwayamsevak.IsSharing,0)=1))
		AND EventApekshitSwayamsevak.IsActive=1;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save Event Apekshit Swayamsevaks
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveEventApekshitSwayamsevakForApp]
	@iPraantID INT=NULL
	,@iEventID INT=NULL 
	,@iSwayamsevakID INT=NULL
	,@iSoochiID INT=NULL
	,@iApekshitOrSharing NVARCHAR(50)=NULL
	,@iModifiedBy INT=NULL
	,@oEventID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
    
	DECLARE @I_FromDate DATE, @I_ToDate DATE;
	DECLARE @I_FromTimeStr NVARCHAR(100), @I_ToTimeStr NVARCHAR(100), @I_Description NVARCHAR(100);
	BEGIN TRY

	SET @oEventID=@iEventID;

	/* For Individual Swayamsevak */
	IF @iSwayamsevakID IS NOT NULL
	BEGIN
		IF EXISTS(SELECT 1 FROM EventApekshitSwayamsevak WITH(NOLOCK) WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID)
			UPDATE EventApekshitSwayamsevak SET
				IsSharing=(CASE WHEN @iApekshitOrSharing='Sharing' THEN 1 ELSE IsSharing END)
				,IsApekshit=(CASE WHEN @iApekshitOrSharing='Apekshit' THEN 1 ELSE IsApekshit END)
				,ModifiedBy=@iModifiedBy
				,ModifiedDate=GETDATE()
			WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID;
		ELSE
			INSERT INTO EventApekshitSwayamsevak(
				PraantID
				,SwayamsevakID
				,EventID
				,IsSharing
				,IsApekshit
				,ModifiedBy)
			VALUES(
				@iPraantID
				,@iSwayamsevakID
				,@iEventID
				,(CASE WHEN @iApekshitOrSharing='Sharing' THEN 1 ELSE 0 END)
				,(CASE WHEN @iApekshitOrSharing='Apekshit' THEN 1 ELSE 0 END)
				,@iModifiedBy);

		/* Create entry in SwayamsevakCalendar, if not available */
		IF NOT EXISTS(SELECT 1 FROM SwayamsevakCalendar WITH(NOLOCK) WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID)
			INSERT INTO SwayamsevakCalendar(
				PraantID
				,SwayamsevakID
				,FromDate
				,ToDate
				,FromTimeStr
				,ToTimeStr
				,EventID
				,Description
				,ModifiedBy)
			SELECT @iPraantID
				,@iSwayamsevakID
				,EventMaster.FromDate
				,EventMaster.ToDate
				,EventMaster.FromTimeStr
				,EventMaster.ToTimeStr
				,@iEventID
				,EventMaster.Description
				,@iModifiedBy
			FROM EventMaster 
			WHERE EventID=@iEventID;
				
	END 

	IF @iSoochiID IS NOT NULL
	BEGIN
		/* Update Apekshit/Sharing Swayamsevaks which already exist and are part of the Soochi */
		UPDATE EventApekshitSwayamsevak SET 
			IsSharing=(CASE WHEN @iApekshitOrSharing='Sharing' THEN 1 ELSE IsSharing END)
			,IsApekshit=(CASE WHEN @iApekshitOrSharing='Apekshit' THEN 1 ELSE IsApekshit END)
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE EventApekshitSwayamsevak.EventID=@iEventID 
			AND EventApekshitSwayamsevak.SwayamsevakID IN (SELECT SwayamsevakID FROM SoochiMember WHERE SoochiID=@iSoochiID
				AND SoochiMember.IsActive=1);

		/* Insert Apekshit/Sharing Swayamsevaks, which are in the Soochi but do not exist in Apekshit list */
		INSERT INTO EventApekshitSwayamsevak(
			PraantID
			,SwayamsevakID
			,EventID
			,IsSharing
			,IsApekshit
			,ModifiedBy)
		SELECT @iPraantID
			,SoochiMember.SwayamsevakID
			,@iEventID
			,(CASE WHEN @iApekshitOrSharing='Sharing' THEN 1 ELSE 0 END)
			,(CASE WHEN @iApekshitOrSharing='Apekshit' THEN 1 ELSE 0 END)
			,@iModifiedBy
		FROM SoochiMember
		WHERE SoochiMember.SoochiID=@iSoochiID
			AND NOT EXISTS(SELECT 1 FROM EventApekshitSwayamsevak WITH(NOLOCK) WHERE EventID=@iEventID 
				AND EventApekshitSwayamsevak.SwayamsevakID=SoochiMember.SwayamsevakID)
			AND SoochiMember.IsActive=1;

		/* Insert into SwayamsevakCalendar, if required */
		SET @I_FromDate=(SELECT FromDate FROM EventMaster WITH(NOLOCK) WHERE EventID=@iEventID);
		SET @I_ToDate=(SELECT ToDate FROM EventMaster WITH(NOLOCK) WHERE EventID=@iEventID);
		SET @I_FromTimeStr=(SELECT FromTimeStr FROM EventMaster WITH(NOLOCK) WHERE EventID=@iEventID);
		SET @I_ToTimeStr=(SELECT ToTimeStr FROM EventMaster WITH(NOLOCK) WHERE EventID=@iEventID);
		SET @I_Description=(SELECT Description FROM EventMaster WITH(NOLOCK) WHERE EventID=@iEventID);
		INSERT INTO SwayamsevakCalendar(
			PraantID
			,SwayamsevakID
			,FromDate
			,ToDate
			,FromTimeStr
			,ToTimeStr
			,EventID
			,Description
			,ModifiedBy)
		SELECT @iPraantID
			,SoochiMember.SwayamsevakID
			,@I_FromDate
			,@I_ToDate
			,@I_FromTimeStr
			,@I_ToTimeStr
			,@iEventID
			,@I_Description
			,@iModifiedBy
		FROM SoochiMember 
		WHERE SoochiMember.SoochiID=@iSoochiID
			AND SoochiMember.IsActive=1
			AND NOT EXISTS(SELECT 1 FROM SwayamsevakCalendar WITH(NOLOCK) WHERE SwayamsevakCalendar.EventID=@iEventID 
				AND SwayamsevakCalendar.SwayamsevakID=SoochiMember.SwayamsevakID);

	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Delete Event Apekshit Swayamsevaks
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteEventApekshitSwayamsevakForApp]
	@iEventID INT=NULL
	,@iSwayamsevakID INT=NULL
	,@iApekshitOrSharing NVARCHAR(20)=NULL
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY
	IF @iApekshitOrSharing='Apekshit'
		UPDATE EventApekshitSwayamsevak SET
			IsApekshit=0
			,IsPresent=0
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID AND IsApekshit=1;

	IF @iApekshitOrSharing='Sharing'
		UPDATE EventApekshitSwayamsevak SET
			IsSharing=0
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID AND IsSharing=1;

	IF EXISTS(SELECT 1 FROM EventApekshitSwayamsevak WITH(NOLOCK) WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID AND IsApekshit=0 AND IsSharing=0)
	BEGIN
		DELETE FROM EventApekshitSwayamsevak 
		WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID AND IsApekshit=0 AND IsSharing=0;

		DELETE FROM SwayamsevakCalendar
		WHERE EventID=@iEventID AND SwayamsevakID=@iSwayamsevakID;
	END

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Change Event Owner
-- ======================================================
ALTER PROCEDURE [dbo].[spChangeEventOwnerForApp]
	@iEventID INT=NULL
	,@iNewOwnerSwayamsevakID INT=NULL
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY
	UPDATE EventMaster SET
		OwnerSwayamsevakID=@iNewOwnerSwayamsevakID
		,ModifiedBy=@iModifiedBy
		,ModifiedDate=GETDATE()
	WHERE EventID=@iEventID;

	/* Update SwayamsevakCalendar for new owner */
	IF NOT EXISTS(SELECT 1 FROM SwayamsevakCalendar WITH(NOLOCK) WHERE EventID=@iEventID AND SwayamsevakID=@iNewOwnerSwayamsevakID AND IsActive=1) 
		INSERT INTO SwayamsevakCalendar(
			PraantID
			,SwayamsevakID
			,FromDate
			,ToDate
			,FromTimeStr
			,ToTimeStr
			,EventID
			,Description
			,ModifiedBy)
		SELECT EventMaster.PraantID
			,@iNewOwnerSwayamsevakID
			,EventMaster.FromDate
			,EventMaster.ToDate
			,EventMaster.FromTimeStr
			,EventMaster.ToTimeStr
			,EventMaster.EventID
			,EventMaster.Description
			,@iModifiedBy
		FROM EventMaster WHERE EventID=@iEventID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Event Vrutta List
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEventVruttaListForApp]
	@iEventID INT=NULL
	,@iEventVruttaID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT EventVrutta.EventVruttaID
		,EventVrutta.PraantID
		,EventVrutta.EventID
		,EventMaster.EventName
		,EventMaster.EventDate
		,EventVrutta.BinduTitle
		,EventVrutta.VruttaDetail
	FROM EventVrutta WITH(NOLOCK) 
	INNER JOIN EventMaster WITH(NOLOCK) ON EventMaster.EventID=EventVrutta.EventID
	WHERE (EventVrutta.EventVruttaID=@iEventVruttaID OR @iEventVruttaID IS NULL)
		AND (EventVrutta.EventID=@iEventID OR @iEventID IS NULL)
		AND EventVrutta.IsActive=1;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Save Event Vrutta
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveEventVruttaForApp]
	@iEventVruttaID INT =NULL
	,@iPraantID INT=NULL
	,@iEventID INT =NULL
	,@iBinduTitle NVARCHAR(50)=NULL
	,@iVruttaDetail NVARCHAR(200)=NULL
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY
	IF EXISTS(SELECT 1 FROM EventVrutta WITH(NOLOCK) WHERE EventID=@iEventID AND EventVruttaID=@iEventVruttaID)
		UPDATE EventVrutta SET
			BinduTitle=@iBinduTitle
			,VruttaDetail=@iVruttaDetail
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE EventID=@iEventID AND EventVruttaID=@iEventVruttaID;

	ELSE
		INSERT INTO EventVrutta(
			PraantID
			,EventID
			,BinduTitle
			,VruttaDetail
			,ModifiedBy)
		VALUES(
			@iPraantID
			,@iEventID
			,@iBinduTitle
			,@iVruttaDetail
			,@iModifiedBy);

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Delete Event Vrutta
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteEventVruttaForApp]
	@iEventVruttaID INT
	,@iModifiedBy INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
    
	BEGIN TRY

	IF EXISTS(SELECT 1 FROM EventVrutta WITH(NOLOCK) WHERE EventVruttaID=@iEventVruttaID) 
		DELETE FROM EventVrutta WHERE EventVruttaID=@iEventVruttaID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Education University for App
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEducationUniversitysForApp]
	@iPraantID INT
	,@iUniversityID INT=NULL
	,@iUniversityName NVARCHAR(50)=NULL
	,@iIsForDistanceLearning BIT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT EducationUniversityMaster.EducationUniversityID
		,EducationUniversityMaster.PraantID
		,EducationUniversityMaster.UniversityName
		,EducationUniversityMaster.IsForDistanceLearning
	FROM EducationUniversityMaster WITH(NOLOCK) 
	WHERE EducationUniversityMaster.PraantID=@iPraantID
		AND (EducationUniversityMaster.EducationUniversityID=@iUniversityID OR @iUniversityID IS NULL)
		AND (EducationUniversityMaster.UniversityName LIKE CONCAT('%',@iUniversityName,'%') OR ISNULL(@iUniversityName,'')='')
		AND (EducationUniversityMaster.IsForDistanceLearning=@iIsForDistanceLearning OR @iIsForDistanceLearning IS NULL)
		AND EducationUniversityMaster.IsActive=1;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Education Institute for App
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEducationInstitutionsForApp]
	@iPraantID INT
	,@iUniversityID INT=NULL
	,@iInstitutionID INT=NULL
	,@iInstitutionName NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT EducationInstitutionMaster.EducationInstitutionID
		,EducationInstitutionMaster.EducationUniversityID
		,EducationInstitutionMaster.PraantID
		,EducationInstitutionMaster.InstitutionName
	FROM EducationInstitutionMaster WITH(NOLOCK) 
	WHERE EducationInstitutionMaster.PraantID=@iPraantID
		AND (EducationInstitutionMaster.EducationUniversityID=@iUniversityID OR @iUniversityID IS NULL)
		AND (EducationInstitutionMaster.EducationInstitutionID=@iInstitutionID OR @iInstitutionID IS NULL)
		AND (EducationInstitutionMaster.InstitutionName LIKE CONCAT('%',@iInstitutionName,'%') OR ISNULL(@iInstitutionName,'')='')
		AND EducationInstitutionMaster.IsActive=1;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Education Program for App
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEducationProgramsForApp]
	@iPraantID INT
	,@iUniversityID INT=NULL
	,@iProgramID INT=NULL
	,@iProgramName NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT EducationProgramMaster.EducationProgramID
		,EducationProgramMaster.EducationUniversityID
		,EducationProgramMaster.PraantID
		,EducationProgramMaster.ProgramName
	FROM EducationProgramMaster WITH(NOLOCK) 
	WHERE EducationProgramMaster.PraantID=@iPraantID
		AND (EducationProgramMaster.EducationProgramID=@iProgramID OR @iProgramID IS NULL)
		AND (EducationProgramMaster.EducationUniversityID=@iUniversityID OR @iUniversityID IS NULL)
		AND (EducationProgramMaster.ProgramName LIKE CONCAT('%',@iProgramName,'%') OR ISNULL(@iProgramName,'')='')
		AND EducationProgramMaster.IsActive=1;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Education Course for App
-- ======================================================
ALTER PROCEDURE [dbo].[spGetEducationCoursesForApp]
	@iPraantID INT
	,@iUniversityID INT=NULL
	,@iCourseID INT=NULL
	,@iCourseName NVARCHAR(50)=NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT DISTINCT EducationCourseMaster.EducationCourseID
		,EducationCourseMaster.EducationUniversityID
		,EducationCourseMaster.PraantID
		,EducationCourseMaster.CourseName
	FROM EducationCourseMaster WITH(NOLOCK) 
	WHERE EducationCourseMaster.PraantID=@iPraantID
		AND (EducationCourseMaster.EducationUniversityID=@iUniversityID OR @iUniversityID IS NULL)
		AND (EducationCourseMaster.EducationCourseID=@iCourseID OR @iCourseID IS NULL)
		AND (EducationCourseMaster.CourseName LIKE CONCAT('%',@iCourseName,'%') OR ISNULL(@iCourseName,'')='')
		AND EducationCourseMaster.IsActive=1;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To Get Districts for App
-- ======================================================
ALTER PROCEDURE [dbo].[spGetDistrictsForApp]
	@iPraantID INT
	,@iAppUserID INT=81
	,@iStateID INT=NULL
	,@iDistrictID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Marathi INT, @Hindi INT, @PrefLangID INT, @PraantID INT
	SELECT @PraantID=PraantID, @PrefLangID=PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) 
	WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT DistrictMaster.DistrictID
		,DistrictMaster.PraantID
		,DistrictMaster.StateID
		,(CASE WHEN @PrefLangID=@Marathi THEN DistrictMaster.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN DistrictMaster.DistrictNameHindi 
			ELSE DistrictMaster.DistrictName END) AS DistrictName
		,DistrictMaster.IsInPraant
	FROM DistrictMaster WITH(NOLOCK) 
	WHERE DistrictMaster.PraantID=@iPraantID
		AND (DistrictMaster.StateID=@iStateID OR @iStateID IS NULL)
		AND (DistrictMaster.DistrictID=@iDistrictID OR @iDistrictID IS NULL)
		AND DistrictMaster.IsActive=1
	ORDER BY DistrictName;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	Refresh Home Screen Data
-- ======================================================
ALTER PROCEDURE [dbo].[spRefreshHomeScreenForApp]
	@iAppUserID INT=NULL
	,@iTargetGeoUnitID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	--DECLARE @iAppUserID  INT=185, @iTargetGeoUnitID INT=98 --106
	DECLARE @I_PraantID INT, @I_DaayitvaForIDSangha INT, @I_DaayitvaForIDGatividhi INT, @I_DaayitvaForIDAayaam INT, @My_DaayitvaGeoUnitID INT;
	DECLARE @My_DaayitvaLevelName NVARCHAR(50), @My_DaayitvaLevelID INT, @FrequencyIDDaily INT, @FrequencyIDWeekly INT, @FrequencyIDMonthly INT;
	DECLARE @My_PrefLanguageID INT, @Marathi INT, @Hindi INT, @English INT, @yesterday DATE, @today DATE;
	--SET @yesterday='2022-08-29' --DATEADD(dd,-1,GETDATE())
	SET @yesterday=DATEADD(dd,-1,GETDATE())
	SET @today=GETDATE()
	SET @I_PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakMaster.SwayamsevakID=@iAppUserID);
	SET @I_DaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Sangha');
	SET @I_DaayitvaForIDGatividhi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Gatividhi');
	SET @I_DaayitvaForIDAayaam=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Aayaam');

	SET @FrequencyIDDaily=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='ShaakhaaFrequency' AND Code='Daily');
	SET @FrequencyIDWeekly=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='ShaakhaaFrequency' AND Code='Weekly');
	SET @FrequencyIDMonthly=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='ShaakhaaFrequency' AND Code='Monthly');
	SET @My_PrefLanguageID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @English=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='English');

	IF @iTargetGeoUnitID IS NULL
		SELECT @My_DaayitvaGeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID, @My_DaayitvaLevelName=LevelMaster.LevelName
			,@My_DaayitvaLevelID=SwayamsevakDaayitva.LevelID
		FROM SwayamsevakDaayitva WITH(NOLOCK)
		INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		INNER JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
		WHERE SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
			AND SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha;
	ELSE 
	BEGIN 
		SET @My_DaayitvaGeoUnitID=@iTargetGeoUnitID
		SELECT @My_DaayitvaLevelName=LevelMaster.LevelName,@My_DaayitvaLevelID=GeoUnitMaster.LevelID
		FROM GeoUnitMaster WITH(NOLOCK)
		INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=GeoUnitMaster.LevelID
		WHERE GeoUnitMaster.GeoUnitID=@iTargetGeoUnitID;
	END

	/* Get the basic Swayamsevak dataset */
	SELECT SwayamsevakMaster.*
	INTO #MySwayamsevaks
	FROM SwayamsevakMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster LinkedGeoUnit WITH(NOLOCK) ON LinkedGeoUnit.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	WHERE SwayamsevakMaster.IsActive=1
		AND ((@My_DaayitvaLevelName='Kshetra' AND LinkedGeoUnit.ParentKshetraID=@My_DaayitvaGeoUnitID) 
		OR (@My_DaayitvaLevelName='Praant' AND LinkedGeoUnit.ParentPraantID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mahaanagar' AND LinkedGeoUnit.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vibhaag' AND LinkedGeoUnit.ParentVibhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Bhaag' AND LinkedGeoUnit.ParentBhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Shahar' AND LinkedGeoUnit.ParentShaharID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Nagar' AND LinkedGeoUnit.ParentNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mandal' AND LinkedGeoUnit.ParentMandalID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Graam' AND LinkedGeoUnit.ParentGraamID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vasti' AND LinkedGeoUnit.ParentVastiID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='UpaNagar' AND LinkedGeoUnit.ParentUpaNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND LinkedGeoUnit.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID)
		OR SwayamsevakMaster.LinkedGeoUnitID=@My_DaayitvaGeoUnitID
		OR SwayamsevakMaster.LinkedShaakhaaID=@My_DaayitvaGeoUnitID)

	/* Get Other Daayitava Counts */
	SELECT DISTINCT SwayamsevakOtherDaayitva.SwayamsevakID
		,SUM(CASE WHEN SwayamsevakOtherDaayitva.SanghaPreritSansthaaID IS NOT NULL THEN 1 ELSE 0 END) SanghaPrerit
		,SUM(CASE WHEN SwayamsevakOtherDaayitva.SanghaPreritSansthaaID IS NULL AND ISNULL(SwayamsevakOtherDaayitva.SocialOrganizationName,'')!='' 
			THEN 1 ELSE 0 END) SocialOrg
	INTO #OtherDaayitva
	FROM SwayamsevakOtherDaayitva WITH(NOLOCK)
	INNER JOIN #MySwayamsevaks WITH(NOLOCK) ON #MySwayamsevaks.SwayamsevakID=SwayamsevakOtherDaayitva.SwayamsevakID
	WHERE SwayamsevakOtherDaayitva.IsCurrent=1 AND SwayamsevakOtherDaayitva.IsActive=1
	GROUP BY SwayamsevakOtherDaayitva.SwayamsevakID

	/* Get Swayamsevak-Kaaryakartaa Counts */
	SELECT 
		/* Count by Age */
		SUM(CASE WHEN FLOOR(DATEDIFF(YEAR,SwayamsevakOtherInfo.BirthDate,@today))<=10 THEN 1 ELSE 0 END) AS ShishuCount
		,SUM(CASE WHEN FLOOR(DATEDIFF(YEAR,SwayamsevakOtherInfo.BirthDate,@today))>10 AND 
			FLOOR(DATEDIFF(YEAR, SwayamsevakOtherInfo.BirthDate,@today))<=16 THEN 1 ELSE 0 END) AS BaalCount
		,SUM(CASE WHEN FLOOR(DATEDIFF(YEAR, SwayamsevakOtherInfo.BirthDate,@today))>16 AND 
			FLOOR(DATEDIFF(YEAR,SwayamsevakOtherInfo.BirthDate,@today))<=25 THEN 1 ELSE 0 END) AS TarunVidyaarthiCount
		,SUM(CASE WHEN FLOOR(DATEDIFF(YEAR, SwayamsevakOtherInfo.BirthDate,@today))>25 AND 
			FLOOR(DATEDIFF(YEAR, SwayamsevakOtherInfo.BirthDate,@today))<=40 THEN 1 ELSE 0 END) AS TarunVyavasaayeeCount
		,SUM(CASE WHEN FLOOR(DATEDIFF(YEAR, SwayamsevakOtherInfo.BirthDate,@today))>40 THEN 1 ELSE 0 END) AS ProudhaVyavasaayeeCount
		,SUM(CASE WHEN SwayamsevakOtherInfo.BirthDate IS NULL THEN 1 ELSE 0 END) AS UnknownAgeCount
		,SUM(CASE WHEN 1=1 THEN 1 ELSE 0 END) AS TotalSwayamsevakCount
		,SUM(CASE WHEN ISNULL(SwayamsevakOtherInfo.IsPratidnyit,0)=1 THEN 1 ELSE 0 END) AS PratidnyitCount

		/* Shikshit Sw Count */
		,SUM(CASE WHEN ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)!=0 THEN 1 ELSE 0 END) AS TrutiyaVarshaShikshitCount
		,SUM(CASE WHEN ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)=0 AND ISNULL(SwayamsevakSanghaShikshan.DwitiyaVarshaYear,0)!=0 
			THEN 1 ELSE 0 END) AS DwitiyaVarshaShikshitCount
		,SUM(CASE WHEN ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)=0 AND ISNULL(SwayamsevakSanghaShikshan.DwitiyaVarshaYear,0)=0 AND 
			ISNULL(SwayamsevakSanghaShikshan.PrathamVarshaYear,0)!=0 THEN 1 ELSE 0 END) AS PrathamVarshaShikshitCount
		,SUM(CASE WHEN ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)=0 AND ISNULL(SwayamsevakSanghaShikshan.DwitiyaVarshaYear,0)=0 AND 
			ISNULL(SwayamsevakSanghaShikshan.PrathamVarshaYear,0)=0 AND ISNULL(SwayamsevakSanghaShikshan.PraathamikYear,0)!=0 
			THEN 1 ELSE 0 END) AS PraathamikShikshitCount
		,SUM(CASE WHEN ISNULL(SwayamsevakSanghaShikshan.TrutiyaVarshaYear,0)=0 AND ISNULL(SwayamsevakSanghaShikshan.DwitiyaVarshaYear,0)=0 AND 
			ISNULL(SwayamsevakSanghaShikshan.PrathamVarshaYear,0)=0 AND ISNULL(SwayamsevakSanghaShikshan.PraathamikYear,0)=0 
			THEN 1 ELSE 0 END) AS NoShikshanCount

		/* Kaaryakartaa Count */
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=1 THEN 1 ELSE 0 END) AS ShaakhaaKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=1 AND ShaakhaaMaster.FrequencyID=@FrequencyIDDaily THEN 1 ELSE 0 END) AS DailyShaakhaaKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=1 AND ShaakhaaMaster.FrequencyID=@FrequencyIDWeekly THEN 1 ELSE 0 END) AS SaaptaahikMilanKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=1 AND ShaakhaaMaster.FrequencyID=@FrequencyIDMonthly THEN 1 ELSE 0 END) AS MaasikMilanKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=2 THEN 1 ELSE 0 END) AS VastiKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=3 THEN 1 ELSE 0 END) AS GraamKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=4 THEN 1 ELSE 0 END) AS MandalKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=5 THEN 1 ELSE 0 END) AS ShaharKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=6 THEN 1 ELSE 0 END) AS NagarKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=7 THEN 1 ELSE 0 END) AS BhaagKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=8 THEN 1 ELSE 0 END) AS VibhaagKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=9 THEN 1 ELSE 0 END) AS MahaanagarKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=10 THEN 1 ELSE 0 END) AS PraantKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=11 THEN 1 ELSE 0 END) AS KshetraKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID=12 THEN 1 ELSE 0 END) AS AkhilBhaaratiyaKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID>3 THEN 1 ELSE 0 END) AS PravaaseeKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha AND DaayitvaGeoUnit.LevelID>=1 THEN 1 ELSE 0 END) AS TotalKaaryakartaaCount

		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDGatividhi THEN 1 ELSE 0 END) AS GatividhiKaaryakartaaCount
		,SUM(CASE WHEN DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDAayaam THEN 1 ELSE 0 END) AS AayaamKaaryakartaaCount

		,SUM(CASE WHEN #OtherDaayitva.SanghaPrerit>0 THEN 1 ELSE 0 END) AS SanghaPreritSansthaaKaaryakartaaCount
		,SUM(CASE WHEN #OtherDaayitva.SocialOrg>0 THEN 1 ELSE 0 END) AS SocialOrganizationKaaryakartaaCount

		,SUM(CASE WHEN SwayamsevakOccupation.OccupationCategoryID IN (20,21,22) THEN 1 ELSE 0 END) AS TotalStudentCount
		,SUM(CASE WHEN SwayamsevakOccupation.OccupationCategoryID IN (24,25,26,27) THEN 1 ELSE 0 END) AS TotalVyavasaayeeCount

	FROM #MySwayamsevaks WITH(NOLOCK)
	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
		AND SwayamsevakOtherInfo.IsActive=1
	LEFT JOIN SwayamsevakSanghaShikshan WITH(NOLOCK) ON SwayamsevakSanghaShikshan.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
		AND SwayamsevakSanghaShikshan.IsActive=1
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=#MySwayamsevaks.SwayamsevakID 
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
	LEFT JOIN GeoUnitMaster DaayitvaGeoUnit WITH(NOLOCK) ON DaayitvaGeoUnit.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
		AND DaayitvaGeoUnit.IsActive=1
	LEFT JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.GeoUnitID=DaayitvaGeoUnit.GeoUnitID
	LEFT JOIN #OtherDaayitva ON #OtherDaayitva.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
		AND SwayamsevakOccupation.IsActive=1

	/* Gatividhi Kaaryakartaa Count */
	SELECT SwayamsevakDaayitva.GatividhiID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
			ELSE GatividhiMaster.GatividhiName END) AS GatividhiName
		,COUNT(*) AS KaaryakartaaCount
	FROM #MySwayamsevaks
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=#MySwayamsevaks.SwayamsevakID 
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID
		AND GatividhiMaster.IsActive=1
	WHERE SwayamsevakDaayitva.GatividhiID IS NOT NULL
	GROUP BY SwayamsevakDaayitva.GatividhiID, GatividhiMaster.GatividhiName
		,GatividhiMaster.GatividhiNameMarathi,GatividhiMaster.GatividhiNameHindi

	/* Aayaam Kaaryakartaa Count */
	SELECT SwayamsevakDaayitva.AayaamID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN AayaamMaster.AayaamNameMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN AayaamMaster.AayaamNameHindi
			ELSE AayaamMaster.AayaamName END) AS AayaamName
		,COUNT(*) AS KaaryakartaaCount
	FROM #MySwayamsevaks
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=#MySwayamsevaks.SwayamsevakID 
		AND SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID
		AND AayaamMaster.IsActive=1
	WHERE SwayamsevakDaayitva.AayaamID IS NOT NULL
	GROUP BY SwayamsevakDaayitva.AayaamID, AayaamMaster.AayaamName
		,AayaamMaster.AayaamNameMarathi,AayaamMaster.AayaamNameHindi

	/* Students count */
	SELECT SwayamsevakOccupation.OccupationCategoryID AS StudentCategoryID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN StaticMaster.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN StaticMaster.CodeForDisplayHindi
			ELSE StaticMaster.CodeForDisplay END) AS StudentCategoryName
		,COUNT(*) AS CountByStudentCategory
	FROM #MySwayamsevaks
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
		AND SwayamsevakOccupation.IsActive=1
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=SwayamsevakOccupation.OccupationCategoryID
	WHERE SwayamsevakOccupation.SwayamsevakOccupationID IS NOT NULL AND SwayamsevakOccupation.OccupationCategoryID IN (20,21,22)
	GROUP BY SwayamsevakOccupation.OccupationCategoryID, StaticMaster.CodeForDisplay
		,StaticMaster.CodeForDisplayMarathi,StaticMaster.CodeForDisplayHindi

	/* Vyavasaayee count */
	SELECT SwayamsevakOccupation.OccupationCategoryID AS VyavasaayeeCategoryID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN StaticMaster.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN StaticMaster.CodeForDisplayHindi
			ELSE StaticMaster.CodeForDisplay END) AS VyavasaayeeCategoryName
		,COUNT(*) AS CountByVyavasaayeeCategory
	FROM #MySwayamsevaks
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
		AND SwayamsevakOccupation.IsActive=1
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=SwayamsevakOccupation.OccupationCategoryID
	WHERE SwayamsevakOccupation.SwayamsevakOccupationID IS NOT NULL AND SwayamsevakOccupation.OccupationCategoryID IN (24,25,26,27)
	GROUP BY SwayamsevakOccupation.OccupationCategoryID, StaticMaster.CodeForDisplay
		,StaticMaster.CodeForDisplayMarathi,StaticMaster.CodeForDisplayHindi

	/* Sangha Prerit Sansthaa Kaaryakartaa Count */
	SELECT SanghaPreritSansthaa.AreaOfOperationID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN StaticMaster.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN StaticMaster.CodeForDisplayHindi
			ELSE StaticMaster.CodeForDisplay END) AS AreaOfOperation
		,COUNT(*) AS KaaryakartaaCount
	FROM #MySwayamsevaks WITH(NOLOCK)
	LEFT JOIN SwayamsevakOtherDaayitva WITH(NOLOCK) ON SwayamsevakOtherDaayitva.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
	LEFT JOIN SanghaPreritSansthaa WITH(NOLOCK) ON SanghaPreritSansthaa.SanghaPreritSansthaaID=SwayamsevakOtherDaayitva.SanghaPreritSansthaaID
		AND SanghaPreritSansthaa.IsActive=1
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=SanghaPreritSansthaa.AreaOfOperationID
	WHERE SwayamsevakOtherDaayitva.SanghaPreritSansthaaID IS NOT NULL 
		AND SwayamsevakOtherDaayitva.IsCurrent=1 AND SwayamsevakOtherDaayitva.IsActive=1
	GROUP BY SanghaPreritSansthaa.AreaOfOperationID,StaticMaster.CodeForDisplay
		,StaticMaster.CodeForDisplayMarathi,StaticMaster.CodeForDisplayHindi

	/* Other Social Org Kaaryakartaa Count */
	SELECT SwayamsevakOtherDaayitva.MainAreaOfOperationID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN StaticMaster.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN StaticMaster.CodeForDisplayHindi
			ELSE StaticMaster.CodeForDisplay END) AS AreaOfOperation
		,COUNT(*) AS KaaryakartaaCount
	FROM #MySwayamsevaks WITH(NOLOCK)
	LEFT JOIN SwayamsevakOtherDaayitva WITH(NOLOCK) ON SwayamsevakOtherDaayitva.SwayamsevakID=#MySwayamsevaks.SwayamsevakID
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=SwayamsevakOtherDaayitva.MainAreaOfOperationID
	WHERE SwayamsevakOtherDaayitva.SocialOrganizationName IS NOT NULL 
		AND SwayamsevakOtherDaayitva.IsCurrent=1 AND SwayamsevakOtherDaayitva.IsActive=1
	GROUP BY SwayamsevakOtherDaayitva.MainAreaOfOperationID,StaticMaster.CodeForDisplay
		,StaticMaster.CodeForDisplayMarathi,StaticMaster.CodeForDisplayHindi

	/* Shaakhaa counts */
	SELECT StaticID AS VayogatID
		--,CodeForDisplay AS VayogatCode
		,(CASE WHEN @My_PrefLanguageID=@Hindi THEN CodeForDisplayHindi
			WHEN @My_PrefLanguageID=@Marathi THEN CodeForDisplayMarathi
			ELSE CodeForDisplay END) AS VayogatCode

		,X.Daily AS ShaakhaaCount
		,X.SankalpitDaily AS SankalpitShaakhaaCount
		,X.Weekly AS SaaptaahikCount
		,X.SankalpitWeekly AS SankalpitSaaptaahikCount
		,X.MaasikMilan AS MaasikMilanCount
		,X.SanghaMandali AS SanghaMandaliCount
	FROM StaticMaster WITH(NOLOCK)
	LEFT JOIN (
	SELECT ShaakhaaMaster.VayogatID
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDDaily AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=0 THEN 1 ELSE 0 END) AS Daily
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDDaily AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=1 THEN 1 ELSE 0 END) AS SankalpitDaily
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDWeekly AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=0 THEN 1 ELSE 0 END) AS Weekly
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDWeekly AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=1 THEN 1 ELSE 0 END) AS SankalpitWeekly
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDMonthly AND GeoUnitMaster.ParentMandalID IS NULL
			AND ShaakhaaMaster.IsSankalpit=0 THEN 1 ELSE 0 END) AS MaasikMilan
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDMonthly AND GeoUnitMaster.ParentMandalID IS NOT NULL 
			AND ShaakhaaMaster.IsSankalpit=0 THEN 1 ELSE 0 END) AS SanghaMandali
	FROM GeoUnitMaster WITH(NOLOCK)
	INNER JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.GeoUnitID=GeoUnitMaster.GeoUnitID
	INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=ShaakhaaMaster.VayogatID AND StaticMaster.PraantID=@I_PraantID
	WHERE GeoUnitMaster.PraantID=@I_PraantID AND ShaakhaaMaster.IsActive=1 --AND ShaakhaaMaster.IsSankalpit=0
		AND ((@My_DaayitvaLevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Praant' AND GeoUnitMaster.ParentPraantID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Graam' AND GeoUnitMaster.ParentGraamID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='Shaakhaa' AND GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@My_DaayitvaGeoUnitID)
			OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID))
	GROUP BY ShaakhaaMaster.VayogatID
	)X ON X.VayogatID=StaticMaster.StaticID
	WHERE StaticMaster.PraantID=@I_PraantID AND StaticMaster.EntityType='ShaakhaaVayogat' AND StaticMaster.IsActive=1;

	/* Shaakhaa Vrutta Data */
	/* Get the basic Shaakhaa dataset */
	SELECT ShaakhaaMaster.*
		,GeoUnitMaster.GeoUnitName
	INTO #MyShaakhaas
	FROM ShaakhaaMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=ShaakhaaMaster.GeoUnitID AND GeoUnitMaster.IsActive=1
	WHERE ISNULL(ShaakhaaMaster.IsSankalpit,0)=0 
		AND ShaakhaaMaster.IsActive=1
		AND ((@My_DaayitvaLevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@My_DaayitvaGeoUnitID) 
		OR (@My_DaayitvaLevelName='Praant' AND GeoUnitMaster.ParentPraantID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Graam' AND GeoUnitMaster.ParentGraamID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID)
		OR GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID)

	/* Vrutta Detail for All Frequency */
	SELECT #MyShaakhaas.ShaakhaaID
		,GeoUnitMaster.GeoUnitName
		,#MyShaakhaas.FrequencyID
		,COUNT(ShaakhaaVrutta.ShaakhaaVruttaID) AS ConductingDaysCount
	INTO #ShaakhaaConductingDays
	FROM #MyShaakhaas
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=#MyShaakhaas.GeoUnitID AND GeoUnitMaster.IsActive=1
	LEFT JOIN ShaakhaaVrutta WITH(NOLOCK) ON ShaakhaaVrutta.ShaakhaaID=#MyShaakhaas.ShaakhaaID
		AND ShaakhaaVrutta.VruttaDate>DATEADD(mm,-1,@today) AND ShaakhaaVrutta.IsActive=1
	GROUP BY #MyShaakhaas.ShaakhaaID,GeoUnitMaster.GeoUnitName,#MyShaakhaas.FrequencyID

	/* First result-set of Shaakhaa Vrutta */
	SELECT #ShaakhaaConductingDays.*
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN StaticMaster.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN StaticMaster.CodeForDisplayHindi
			ELSE StaticMaster.CodeForDisplay END) AS FrequencyCode 
	FROM #ShaakhaaConductingDays
	INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=#ShaakhaaConductingDays.FrequencyID

	/* Shaakhaa, Saaptaahik, Maasik Vrutta Summary */
	SELECT SUM(CASE WHEN FrequencyID=34 AND ConductingDaysCount=0 THEN 1 ELSE 0 END) AS ShaakhaaEQ0
		,SUM(CASE WHEN FrequencyID=34 AND (ConductingDaysCount BETWEEN 1 AND 24) THEN 1 ELSE 0 END) AS Shaakhaa1To24
		,SUM(CASE WHEN FrequencyID=34 AND ConductingDaysCount>=25 THEN 1 ELSE 0 END) AS ShaakhaaGTE25
		,SUM(CASE WHEN FrequencyID=34 AND ConductingDaysCount>=30 THEN 1 ELSE 0 END) AS ShaakhaaEQ30
		,SUM(CASE WHEN FrequencyID=35 AND ConductingDaysCount=0 THEN 1 ELSE 0 END) AS SaaptaahikEQ0
		,SUM(CASE WHEN FrequencyID=35 AND (ConductingDaysCount BETWEEN 1 AND 3) THEN 1 ELSE 0 END) AS Saaptaahik1To3
		,SUM(CASE WHEN FrequencyID=35 AND ConductingDaysCount>=4 THEN 1 ELSE 0 END) AS SaaptaahikGTE4
		,SUM(CASE WHEN FrequencyID=36 AND ConductingDaysCount=0 THEN 1 ELSE 0 END) AS MaasikEQ0
		,SUM(CASE WHEN FrequencyID=36 AND ConductingDaysCount>=1 THEN 1 ELSE 0 END) AS MaasikEQ1
	FROM #ShaakhaaConductingDays

	/* Yesterday Vrutta (Detail) of Target GeoUnit*/
	SELECT GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName
		,#MyShaakhaas.ShaakhaaID
		,#MyShaakhaas.FrequencyID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN freq.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN freq.CodeForDisplayHindi
			ELSE freq.CodeForDisplay END) AS FrequencyCode 
		,#MyShaakhaas.VayogatID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN vayo.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN vayo.CodeForDisplayHindi
			ELSE vayo.CodeForDisplay END) AS VayogatCode 
		,ShaakhaaVrutta.ShishuCount
		,ShaakhaaVrutta.BaalVidyaarthiCount
		,ShaakhaaVrutta.TarunVidyaarthiCount
		,ShaakhaaVrutta.TarunVyavasaayeeCount
		,ShaakhaaVrutta.ProudhaVyavasaayeeCount
		,ShaakhaaVrutta.AbhyaagatCount
	FROM #MyShaakhaas
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=#MyShaakhaas.GeoUnitID AND GeoUnitMaster.IsActive=1
	INNER JOIN ShaakhaaVrutta WITH(NOLOCK) ON ShaakhaaVrutta.ShaakhaaID=#MyShaakhaas.ShaakhaaID
		AND ShaakhaaVrutta.VruttaDate=@yesterday AND ShaakhaaVrutta.IsActive=1
	INNER JOIN StaticMaster freq WITH(NOLOCK) ON freq.StaticID=#MyShaakhaas.FrequencyID
	INNER JOIN StaticMaster vayo WITH(NOLOCK) ON vayo.StaticID=#MyShaakhaas.VayogatID
	ORDER BY #MyShaakhaas.FrequencyID, #MyShaakhaas.VayogatID

	/* Bhaugolik Vistaar Vrutta */
	SELECT SUM(CASE WHEN LevelID=6 THEN 1 ELSE 0 END) AS TotalNagarCount
		,SUM(CASE WHEN LevelID=6 AND HasGraaminKshetra=1 THEN 1 ELSE 0 END) AS TotalNagarCountGraamin
		,SUM(CASE WHEN LevelID=6 AND HasGraaminKshetra=0 THEN 1 ELSE 0 END) AS TotalNagarCountShahari
		,SUM(CASE WHEN LevelID=5 THEN 1 ELSE 0 END) AS TotalShaharCount
		,SUM(CASE WHEN LevelID=4 THEN 1 ELSE 0 END) AS TotalMandalCount
		,SUM(CASE WHEN LevelID=3 THEN 1 ELSE 0 END) AS TotalGraamCount
		,SUM(CASE WHEN LevelID=2 THEN 1 ELSE 0 END) AS TotalVastiCount
		,SUM(CASE WHEN LevelID=1 THEN 1 ELSE 0 END) AS TotalShaakhaaCount

		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=1 THEN 1 ELSE 0 END) AS ShaakhaaYuktaNagarCount
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 THEN 1 ELSE 0 END) AS SaaptaahikYuktaNagarCount
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			THEN 1 ELSE 0 END) AS MandaliYuktaNagarCount
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 THEN 1 ELSE 0 END) AS GatividhiYuktaNagarCount

		/* Nagar - Graamin */
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=1 AND HasGraaminKshetra=1 THEN 1 ELSE 0 END) AS ShaakhaaYuktaNagarCountGraamin
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 AND HasGraaminKshetra=1 THEN 1 ELSE 0 END) AS SaaptaahikYuktaNagarCountGraamin
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			AND HasGraaminKshetra=1 THEN 1 ELSE 0 END) AS MandaliYuktaNagarCountGraamin
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 AND HasGraaminKshetra=1 THEN 1 ELSE 0 END) AS GatividhiYuktaNagarCountGraamin

		/* Nagar - Shahari */
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=1 AND HasGraaminKshetra=0 THEN 1 ELSE 0 END) AS ShaakhaaYuktaNagarCountShahari
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 AND HasGraaminKshetra=0 THEN 1 ELSE 0 END) AS SaaptaahikYuktaNagarCountShahari
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			AND HasGraaminKshetra=0 THEN 1 ELSE 0 END) AS MandaliYuktaNagarCountShahari
		,SUM(CASE WHEN LevelID=6 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 AND HasGraaminKshetra=0 THEN 1 ELSE 0 END) AS GatividhiYuktaNagarCountShahari

		,SUM(CASE WHEN LevelID=5 AND ISNULL(IsShaakhaaYukta,0)=1 THEN 1 ELSE 0 END) AS ShaakhaaYuktaShaharCount
		,SUM(CASE WHEN LevelID=5 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 THEN 1 ELSE 0 END) AS SaaptaahikYuktaShaharCount
		,SUM(CASE WHEN LevelID=5 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			THEN 1 ELSE 0 END) AS MandaliYuktaShaharCount
		,SUM(CASE WHEN LevelID=5 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 THEN 1 ELSE 0 END) AS GatividhiYuktaShaharCount

		,SUM(CASE WHEN LevelID=4 AND ISNULL(IsShaakhaaYukta,0)=1 THEN 1 ELSE 0 END) AS ShaakhaaYuktaMandalCount
		,SUM(CASE WHEN LevelID=4 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 THEN 1 ELSE 0 END) AS SaaptaahikYuktaMandalCount
		,SUM(CASE WHEN LevelID=4 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			THEN 1 ELSE 0 END) AS MandaliYuktaMandalCount
		,SUM(CASE WHEN LevelID=4 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 THEN 1 ELSE 0 END) AS GatividhiYuktaMandalCount

		,SUM(CASE WHEN LevelID=3 AND ISNULL(IsShaakhaaYukta,0)=1 THEN 1 ELSE 0 END) AS ShaakhaaYuktaGraamCount
		,SUM(CASE WHEN LevelID=3 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 THEN 1 ELSE 0 END) AS SaaptaahikYuktaGraamCount
		,SUM(CASE WHEN LevelID=3 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			THEN 1 ELSE 0 END) AS MandaliYuktaGraamCount
		,SUM(CASE WHEN LevelID=3 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 THEN 1 ELSE 0 END) AS GatividhiYuktaGraamCount

		,SUM(CASE WHEN LevelID=2 AND ISNULL(IsShaakhaaYukta,0)=1 THEN 1 ELSE 0 END) AS ShaakhaaYuktaVastiCount
		,SUM(CASE WHEN LevelID=2 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=1 THEN 1 ELSE 0 END) AS SaaptaahikYuktaVastiCount
		,SUM(CASE WHEN LevelID=2 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=1 
			THEN 1 ELSE 0 END) AS MandaliYuktaVastiCount
		,SUM(CASE WHEN LevelID=2 AND ISNULL(IsShaakhaaYukta,0)=0 AND ISNULL(IsSaaptaahikYukta,0)=0 AND ISNULL(IsMandaliYukta,0)=0 AND 
			ISNULL(IsGatividhiYukta,0)=1 THEN 1 ELSE 0 END) AS GatividhiYuktaVastiCount
	FROM GeoUnitMaster WITH(NOLOCK)
	WHERE GeoUnitMaster.IsActive=1
	AND ((@My_DaayitvaLevelName='AkhilBhaaratiya' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentAkhilBhaaratiyaID) OR
		(@My_DaayitvaLevelName='Kshetra' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentKshetraID) OR
		(@My_DaayitvaLevelName='Praant' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentPraantID) OR
		(@My_DaayitvaLevelName='Mahaanagar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentMahaanagarID) OR
		(@My_DaayitvaLevelName='Vibhaag' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentVibhaagID) OR
		(@My_DaayitvaLevelName='Bhaag' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentBhaagID) OR
		(@My_DaayitvaLevelName='Shahar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentShaharID) OR
		(@My_DaayitvaLevelName='Nagar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentNagarID) OR
		(@My_DaayitvaLevelName='Mandal' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentMandalID) OR
		(@My_DaayitvaLevelName='Graam' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentGraamID) OR
		(@My_DaayitvaLevelName='Vasti' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentVastiID) 
		)

	/* Yesterday Vrutta of Praant */
	SELECT ShaakhaaMaster.VayogatID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN vayogat.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN vayogat.CodeForDisplayHindi
			ELSE vayogat.CodeForDisplay END) AS VayogatCode 
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDDaily AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=0 THEN 1 ELSE 0 END) AS ShaakhaaCount
		,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDWeekly AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=0 THEN 1 ELSE 0 END) AS SaaptaahikCount
	FROM ShaakhaaMaster WITH(NOLOCK)
	INNER JOIN ShaakhaaVrutta WITH(NOLOCK) ON ShaakhaaVrutta.ShaakhaaID=ShaakhaaMaster.ShaakhaaID
	INNER JOIN StaticMaster vayogat WITH(NOLOCK) ON vayogat.StaticID=ShaakhaaMaster.VayogatID
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=ShaakhaaMaster.GeoUnitID
	WHERE ShaakhaaVrutta.VruttaDate=@yesterday AND ShaakhaaMaster.IsActive=1 AND GeoUnitMaster.IsActive=1
	GROUP BY ShaakhaaMaster.VayogatID,vayogat.CodeForDisplay,vayogat.CodeForDisplayMarathi,vayogat.CodeForDisplayHindi

	--/* Sankalp Data */
	--SELECT ShaakhaaMaster.VayogatID
	--	,(CASE WHEN @My_PrefLanguageID=@Marathi THEN vayogat.CodeForDisplayMarathi
	--		WHEN @My_PrefLanguageID=@Hindi THEN vayogat.CodeForDisplayHindi
	--		ELSE vayogat.CodeForDisplay END) AS VayogatCode 
	--	,ShaakhaaMaster.SankalpAadhaar
	--	,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDDaily THEN 1 ELSE 0 END) AS SankalpitShaakhaaCount
	--	,SUM(CASE WHEN ShaakhaaMaster.FrequencyID=@FrequencyIDWeekly THEN 1 ELSE 0 END) AS SankalpitSaaptaahikCount
	--FROM ShaakhaaMaster WITH(NOLOCK)
	--LEFT JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=ShaakhaaMaster.SankalpAadhaarSwayamsevakID
	--INNER JOIN StaticMaster vayogat WITH(NOLOCK) ON vayogat.StaticID=ShaakhaaMaster.VayogatID
	--INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=ShaakhaaMaster.GeoUnitID
	--WHERE ShaakhaaMaster.IsSankalpit=1 AND ShaakhaaMaster.IsActive=1 AND GeoUnitMaster.IsActive=1
	--	AND ((@My_DaayitvaLevelName='AkhilBhaaratiya' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentAkhilBhaaratiyaID) OR
	--		(@My_DaayitvaLevelName='Kshetra' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentKshetraID) OR
	--		(@My_DaayitvaLevelName='Praant' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentPraantID) OR
	--		(@My_DaayitvaLevelName='Mahaanagar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentMahaanagarID) OR
	--		(@My_DaayitvaLevelName='Vibhaag' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentVibhaagID) OR
	--		(@My_DaayitvaLevelName='Bhaag' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentBhaagID) OR
	--		(@My_DaayitvaLevelName='Shahar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentShaharID) OR
	--		(@My_DaayitvaLevelName='Nagar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentNagarID) OR
	--		(@My_DaayitvaLevelName='Mandal' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentMandalID) OR
	--		(@My_DaayitvaLevelName='Graam' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentGraamID) OR
	--		(@My_DaayitvaLevelName='Vasti' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentVastiID) 
	--		)
	--GROUP BY ShaakhaaMaster.SankalpAadhaar, ShaakhaaMaster.VayogatID,vayogat.CodeForDisplay,vayogat.CodeForDisplayMarathi
	--	,vayogat.CodeForDisplayHindi

	/* Sankalp Data */
	SELECT ShaakhaaMaster.VayogatID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN vayogat.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN vayogat.CodeForDisplayHindi
			ELSE vayogat.CodeForDisplay END) AS VayogatCode 
		,ShaakhaaMaster.FrequencyID
		,(CASE WHEN ShaakhaaMaster.SankalpAadhaar='Kaaryakartaa' THEN 
			(CASE WHEN EXISTS (SELECT 1 FROM SwayamsevakDaayitva WITH(NOLOCK)
				INNER JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID 
					AND DaayitvaMaster.IsPravaasiDaayitva=1
				WHERE SwayamsevakDaayitva.SwayamsevakID=ShaakhaaMaster.SankalpAadhaarSwayamsevakID
				AND SwayamsevakDaayitva.isActive=1
				AND SwayamsevakDaayitva.IsCurrent=1) 
				THEN 'PravaasiKaaryakartaa' ELSE 'AnyaKaaryakartaa' END)
			ELSE ShaakhaaMaster.SankalpAadhaar
			END) AS SankalpAadhaar
	INTO #SankalpData
	FROM ShaakhaaMaster WITH(NOLOCK)
	LEFT JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=ShaakhaaMaster.SankalpAadhaarSwayamsevakID
	INNER JOIN StaticMaster vayogat WITH(NOLOCK) ON vayogat.StaticID=ShaakhaaMaster.VayogatID
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=ShaakhaaMaster.GeoUnitID
	WHERE ShaakhaaMaster.IsSankalpit=1 AND ShaakhaaMaster.IsActive=1 AND GeoUnitMaster.IsActive=1
		AND ((@My_DaayitvaLevelName='AkhilBhaaratiya' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentAkhilBhaaratiyaID) OR
			(@My_DaayitvaLevelName='Kshetra' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentKshetraID) OR
			(@My_DaayitvaLevelName='Praant' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentPraantID) OR
			(@My_DaayitvaLevelName='Mahaanagar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentMahaanagarID) OR
			(@My_DaayitvaLevelName='Vibhaag' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentVibhaagID) OR
			(@My_DaayitvaLevelName='Bhaag' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentBhaagID) OR
			(@My_DaayitvaLevelName='Shahar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentShaharID) OR
			(@My_DaayitvaLevelName='Nagar' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentNagarID) OR
			(@My_DaayitvaLevelName='Mandal' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentMandalID) OR
			(@My_DaayitvaLevelName='Graam' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentGraamID) OR
			(@My_DaayitvaLevelName='Vasti' AND @My_DaayitvaGeoUnitID=GeoUnitMaster.ParentVastiID) 
			)

	SELECT #SankalpData.VayogatID,#SankalpData.VayogatCode,#SankalpData.SankalpAadhaar
		,SUM(CASE WHEN #SankalpData.FrequencyID=@FrequencyIDDaily THEN 1 ELSE 0 END) AS SankalpitShaakhaaCount
		,SUM(CASE WHEN #SankalpData.FrequencyID=@FrequencyIDWeekly THEN 1 ELSE 0 END) AS SankalpitSaaptaahikCount
	FROM #SankalpData
	GROUP BY  #SankalpData.VayogatID,#SankalpData.VayogatCode,#SankalpData.SankalpAadhaar

	/* AppVersion */
	SELECT VersionNumber
		,BuildNumber
	FROM AppVersion WITH(NOLOCK) WHERE IsLatest=1 AND IsActive=1;

	/* Yesterday Vrutta (Summary) */
	SELECT (CASE WHEN @My_DaayitvaLevelID>7 THEN ParentBhaag.GeoUnitID ELSE ParentNagar.GeoUnitID END) AS GeoUnitID
		,(CASE WHEN @My_DaayitvaLevelID>7 THEN ParentBhaag.GeoUnitName ELSE ParentNagar.GeoUnitName END) AS GeoUnitName
		,#MyShaakhaas.VayogatID
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN vayo.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN vayo.CodeForDisplayHindi
			ELSE vayo.CodeForDisplay END) AS VayogatCode 
		,SUM(CASE WHEN #MyShaakhaas.FrequencyID=@FrequencyIDDaily THEN 1 ELSE 0 END) AS ShaakhaaCount
		,SUM(CASE WHEN #MyShaakhaas.FrequencyID=@FrequencyIDWeekly THEN 1 ELSE 0 END) AS SaaptaahikCount
		,SUM(CASE WHEN #MyShaakhaas.FrequencyID=@FrequencyIDMonthly THEN 1 ELSE 0 END) AS MilanMandaliCount
	FROM #MyShaakhaas
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=#MyShaakhaas.GeoUnitID AND GeoUnitMaster.IsActive=1
	INNER JOIN ShaakhaaVrutta WITH(NOLOCK) ON ShaakhaaVrutta.ShaakhaaID=#MyShaakhaas.ShaakhaaID
		AND ShaakhaaVrutta.VruttaDate=@yesterday AND ShaakhaaVrutta.IsActive=1
	LEFT JOIN GeoUnitMaster ParentBhaag WITH(NOLOCK) ON ParentBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID AND ParentBhaag.IsActive=1
	LEFT JOIN GeoUnitMaster ParentNagar WITH(NOLOCK) ON ParentNagar.GeoUnitID=GeoUnitMaster.ParentNagarID AND ParentNagar.IsActive=1
	INNER JOIN StaticMaster freq WITH(NOLOCK) ON freq.StaticID=#MyShaakhaas.FrequencyID
	INNER JOIN StaticMaster vayo WITH(NOLOCK) ON vayo.StaticID=#MyShaakhaas.VayogatID
	GROUP BY (CASE WHEN @My_DaayitvaLevelID>7 THEN ParentBhaag.GeoUnitID ELSE ParentNagar.GeoUnitID END)
		,(CASE WHEN @My_DaayitvaLevelID>7 THEN ParentBhaag.GeoUnitName ELSE ParentNagar.GeoUnitName END)
		, #MyShaakhaas.VayogatID,vayo.CodeForDisplayMarathi,vayo.CodeForDisplayHindi,vayo.CodeForDisplay
		,(CASE WHEN @My_DaayitvaLevelID>7 THEN ParentBhaag.DisplaySequence ELSE ParentNagar.DisplaySequence END)
	ORDER BY (CASE WHEN @My_DaayitvaLevelID>7 THEN ParentBhaag.DisplaySequence ELSE ParentNagar.DisplaySequence END)
		,#MyShaakhaas.VayogatID;

	DROP TABLE #MyShaakhaas
	DROP TABLE #ShaakhaaConductingDays
	DROP TABLE #OtherDaayitva
	DROP TABLE #MySwayamsevaks
	DROP TABLE #SankalpData
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 17-04-2022
-- Description:	get Shakhaa Vrutta for Dashboard
-- ======================================================
ALTER PROCEDURE [dbo].[spRefreshShaakhaaVruttaForApp]
	@iAppUserID INT=NULL
	,@iTargetGeoUnitID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	--DECLARE @iAppUserID  INT=81, @iTargetGeoUnitID INT=195
	DECLARE @I_PraantID INT, @I_DaayitvaForIDSangha INT, @I_DaayitvaForIDGatividhi INT, @I_DaayitvaForIDAayaam INT, @My_DaayitvaGeoUnitID INT;
	DECLARE @My_DaayitvaLevelName NVARCHAR(50), @FrequencyIDDaily INT, @FrequencyIDWeekly INT, @FrequencyIDMonthly INT;
	DECLARE @My_PrefLanguageID INT, @Marathi INT, @Hindi INT, @English INT;
	SET @I_PraantID=(SELECT PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakMaster.SwayamsevakID=@iAppUserID);
	SET @I_DaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Sangha');
	SET @I_DaayitvaForIDGatividhi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Gatividhi');
	SET @I_DaayitvaForIDAayaam=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='DaayitvaFor' AND Code='Aayaam');

	SET @FrequencyIDDaily=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='ShaakhaaFrequency' AND Code='Daily');
	SET @FrequencyIDWeekly=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='ShaakhaaFrequency' AND Code='Weekly');
	SET @FrequencyIDMonthly=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='ShaakhaaFrequency' AND Code='Monthly');
	SET @My_PrefLanguageID=(SELECT PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID);
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='Hindi');
	SET @English=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@I_PraantID AND EntityType='PreferredLanguage' AND Code='English');

	IF @iTargetGeoUnitID IS NULL
		SELECT @My_DaayitvaGeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
			,@My_DaayitvaLevelName=LevelMaster.LevelName
		FROM SwayamsevakDaayitva WITH(NOLOCK)
		INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
		INNER JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID
		WHERE SwayamsevakDaayitva.IsCurrent=1 AND SwayamsevakDaayitva.IsActive=1
			AND SwayamsevakDaayitva.SwayamsevakID=@iAppUserID 
			AND DaayitvaMaster.DaayitvaForID=@I_DaayitvaForIDSangha;
	ELSE 
	BEGIN 
		SET @My_DaayitvaGeoUnitID=@iTargetGeoUnitID
		SELECT @My_DaayitvaLevelName=LevelMaster.LevelName 
		FROM GeoUnitMaster WITH(NOLOCK)
		INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=GeoUnitMaster.LevelID
		WHERE GeoUnitMaster.GeoUnitID=@iTargetGeoUnitID;
	END

	/* Get the basic Shaakhaa dataset */
	SELECT ShaakhaaMaster.*
		,GeoUnitMaster.GeoUnitName
	INTO #MyShaakhaas
	FROM ShaakhaaMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=ShaakhaaMaster.GeoUnitID
	WHERE (@My_DaayitvaLevelName='Kshetra' AND GeoUnitMaster.ParentKshetraID=@My_DaayitvaGeoUnitID) 
		OR (@My_DaayitvaLevelName='Praant' AND GeoUnitMaster.ParentPraantID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mahaanagar' AND GeoUnitMaster.ParentMahaanagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Graam' AND GeoUnitMaster.ParentGraamID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='UpaNagar' AND GeoUnitMaster.ParentUpaNagarID=@My_DaayitvaGeoUnitID)
		OR (@My_DaayitvaLevelName='AkhilBhaaratiya' AND GeoUnitMaster.ParentAkhilBhaaratiyaID=@My_DaayitvaGeoUnitID)
		OR GeoUnitMaster.GeoUnitID=@My_DaayitvaGeoUnitID

	/* Vrutta Detail for All Frequency */
	SELECT #MyShaakhaas.ShaakhaaID
		,GeoUnitMaster.GeoUnitName
		,#MyShaakhaas.FrequencyID
		,COUNT(ShaakhaaVrutta.ShaakhaaVruttaID) AS ConductingDaysCount
	INTO #ShaakhaaConductingDays
	FROM #MyShaakhaas
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=#MyShaakhaas.GeoUnitID
	LEFT JOIN ShaakhaaVrutta WITH(NOLOCK) ON ShaakhaaVrutta.ShaakhaaID=#MyShaakhaas.ShaakhaaID
		AND ShaakhaaVrutta.VruttaDate>DATEADD(mm,-1,GETDATE())
	GROUP BY #MyShaakhaas.ShaakhaaID,GeoUnitMaster.GeoUnitName,#MyShaakhaas.FrequencyID

	/* First result-set */
	SELECT #ShaakhaaConductingDays.*
		,(CASE WHEN @My_PrefLanguageID=@Marathi THEN StaticMaster.CodeForDisplayMarathi
			WHEN @My_PrefLanguageID=@Hindi THEN StaticMaster.CodeForDisplayHindi
			ELSE StaticMaster.CodeForDisplay END) AS FrequencyCode 
	FROM #ShaakhaaConductingDays
	INNER JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=#ShaakhaaConductingDays.FrequencyID

	/* Shaakhaa, Saaptaahik, Maasik Vrutta Summary */
	SELECT SUM(CASE WHEN FrequencyID=34 AND ConductingDaysCount=0 THEN 1 ELSE 0 END) AS ShaakhaaEQ0
		,SUM(CASE WHEN FrequencyID=34 AND (ConductingDaysCount BETWEEN 1 AND 24) THEN 1 ELSE 0 END) AS Shaakhaa1To24
		,SUM(CASE WHEN FrequencyID=34 AND ConductingDaysCount>=25 THEN 1 ELSE 0 END) AS ShaakhaaGTE25
		,SUM(CASE WHEN FrequencyID=34 AND ConductingDaysCount>=30 THEN 1 ELSE 0 END) AS ShaakhaaEQ30
		,SUM(CASE WHEN FrequencyID=35 AND ConductingDaysCount=0 THEN 1 ELSE 0 END) AS SaaptaahikEQ0
		,SUM(CASE WHEN FrequencyID=35 AND (ConductingDaysCount BETWEEN 1 AND 3) THEN 1 ELSE 0 END) AS Saaptaahik1To3
		,SUM(CASE WHEN FrequencyID=35 AND ConductingDaysCount>=4 THEN 1 ELSE 0 END) AS SaaptaahikGTE4
		,SUM(CASE WHEN FrequencyID=36 AND ConductingDaysCount=0 THEN 1 ELSE 0 END) AS MaasikEQ0
		,SUM(CASE WHEN FrequencyID=36 AND ConductingDaysCount>=1 THEN 1 ELSE 0 END) AS MaasikEQ1
	FROM #ShaakhaaConductingDays

	DROP TABLE #MyShaakhaas
	DROP TABLE #ShaakhaaConductingDays
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	get Abhiyaan Attendance
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanAttendanceGridForApp]
	 @iGeoUnitID INT =NULL
AS
BEGIN
	SET NOCOUNT ON;

	SELECT AbhiyaanAttendance.AbhiyaanAttendanceID
		,AbhiyaanParticipant.PraantID
        ,AbhiyaanParticipant.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
        ,AbhiyaanParticipant.AbhiyaanID
		,AbhiyaanParticipant.AbhiyaanParticipantID
		,AbhiyaanParticipant.ParticipantName
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-15' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '15-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-16' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '16-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-17' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '17-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-18' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '18-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-19' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '19-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-20' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '20-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-21' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '21-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-22' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '22-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-23' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '23-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-24' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '24-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-25' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '25-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-26' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '26-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-27' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '27-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-28' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '28-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-29' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '29-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-30' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '30-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-31' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '31-Jan-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-01' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '01-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-02' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '02-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-03' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '03-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-04' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '04-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-05' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '05-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-06' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '06-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-07' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '07-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-08' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '08-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-09' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '09-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-10' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '10-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-11' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '11-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-12' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '12-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-13' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '13-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-14' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '14-Feb-2021'
		,MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-15' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END) AS '15-Feb-2021'
		,COUNT(CASE WHEN ISNULL(AbhiyaanAttendance.IsPresent,0) = 1 THEN AbhiyaanParticipant.AbhiyaanParticipantID END) AS TotalDays
	FROM AbhiyaanParticipant
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanParticipant.GeoUnitID
	LEFT JOIN AbhiyaanAttendance ON AbhiyaanAttendance.AbhiyaanParticipantID=AbhiyaanParticipant.AbhiyaanParticipantID
	WHERE AbhiyaanParticipant.GeoUnitID=@iGeoUnitID
	GROUP BY AbhiyaanAttendance.AbhiyaanAttendanceID
		,AbhiyaanParticipant.PraantID
        ,AbhiyaanParticipant.GeoUnitID
        ,GeoUnitMaster.GeoUnitName
        ,AbhiyaanParticipant.AbhiyaanID
		,AbhiyaanParticipant.AbhiyaanParticipantID,ParticipantName
	ORDER BY ParticipantName;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	get Abhiyaan Vrutta Graph
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanVruttaGraphByGeoUnitForApp]
	 @iGeoUnitID INT=NULL
	,@iAbhiyaanID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @I_LevelName NVARCHAR(50), @I_GeoUnitName NVARCHAR(50);
    DECLARE @I_Today DATE, @I_Date1 DATE, @I_Date2 DATE, @I_Date3 DATE, @I_Date4 DATE, @I_Date5 DATE, @I_Date6 DATE, @I_Date7 DATE; 
    
    SET @I_LevelName=(SELECT LevelName FROM GeoUnitMaster INNER JOIN LevelMaster ON LevelMaster.LevelID=GeoUnitMaster.LevelID
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
	SET @I_GeoUnitName=(SELECT GeoUnitName FROM GeoUnitMaster WHERE GeoUnitID=@iGeoUnitID);

	SET @I_Today=GETDATE()
	SET @I_Date1=DATEADD(DAY,-1,@I_Today);
	SET @I_Date7=DATEADD(DAY, -7,@I_Today);
    
	/* Get Date-wise summary for Parent */
	SELECT AbhiyaanVrutta.PraantID
        ,(CASE WHEN @I_LevelName='Bhaag' THEN GBhaag.GeoUnitID WHEN @I_LevelName='Nagar' THEN GNagar.GeoUnitID 
			WHEN @I_LevelName='Shahar' THEN GShahar.GeoUnitID WHEN @I_LevelName='Mandal' THEN GMandal.GeoUnitID
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitID WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitID END) AS GeoUnitID
        ,(CASE WHEN @I_LevelName='Bhaag' THEN GBhaag.GeoUnitName WHEN @I_LevelName='Nagar' THEN GNagar.GeoUnitName
			WHEN @I_LevelName='Shahar' THEN GShahar.GeoUnitName WHEN @I_LevelName='Mandal' THEN GMandal.GeoUnitName
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitName WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitName END) AS GeoUnitName
        ,(CASE WHEN @I_LevelName='Bhaag' THEN GBhaag.LevelID WHEN @I_LevelName='Nagar' THEN GNagar.LevelID 
			WHEN @I_LevelName='Shahar' THEN GShahar.LevelID WHEN @I_LevelName='Mandal' THEN GMandal.LevelID
            WHEN @I_LevelName='Graam' THEN GGraam.LevelID WHEN @I_LevelName='Vasti' THEN GVasti.LevelID END) AS LevelID
        ,@I_LevelName AS LevelName
        ,1 AS IsParent
		,AbhiyaanVrutta.VruttaDate
		,SUM(ISNULL(HouseCount,0)) AS HouseCount
        ,SUM(XX.ParticipantCount) AS ParticipantCount
        ,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS TotalAmount
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
    LEFT JOIN GeoUnitMaster GBhaag ON GBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
    LEFT JOIN GeoUnitMaster GShahar ON GShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
    LEFT JOIN GeoUnitMaster GNagar ON GNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
    LEFT JOIN GeoUnitMaster GMandal ON GMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
    LEFT JOIN GeoUnitMaster GGraam ON GGraam.GeoUnitID=GeoUnitMaster.GeoUnitID AND @I_LevelName='Graam'
    LEFT JOIN GeoUnitMaster GVasti ON GVasti.GeoUnitID=GeoUnitMaster.GeoUnitID AND @I_LevelName='Vasti'
	LEFT JOIN (SELECT AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate
			,COUNT(AbhiyaanAttendance.AbhiyaanParticipantID) AS ParticipantCount
		FROM AbhiyaanAttendance 
		INNER JOIN AbhiyaanParticipant ON AbhiyaanParticipant.AbhiyaanParticipantID=AbhiyaanAttendance.AbhiyaanParticipantID 
		WHERE AbhiyaanAttendance.IsPresent=1 AND AbhiyaanAttendance.AbhiyaanID=@iAbhiyaanID
		GROUP BY AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate) XX 
		ON XX.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND XX.WorkDate=AbhiyaanVrutta.VruttaDate
	WHERE ((@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID) OR
           (@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID) OR
           (@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID) OR
           (@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID) OR
           (@I_LevelName IN ('Graam','Vasti') AND GeoUnitMaster.GeoUnitID=@iGeoUnitID))
		AND (AbhiyaanVrutta.VruttaDate BETWEEN @I_Date7 AND @I_Date1)
	GROUP BY AbhiyaanVrutta.PraantID,AbhiyaanVrutta.VruttaDate, 
		(CASE WHEN @I_LevelName='Bhaag' THEN GeoUnitMaster.ParentBhaagID 
			WHEN @I_LevelName='Nagar' THEN GeoUnitMaster.ParentNagarID
            WHEN @I_LevelName='Shahar' THEN GeoUnitMaster.ParentShaharID
            WHEN @I_LevelName='Mandal' THEN GeoUnitMaster.ParentMandalID
            WHEN @I_LevelName IN ('Graam','Vasti') THEN GeoUnitMaster.GeoUnitID END),
			(CASE WHEN @I_LevelName='Bhaag' THEN GBhaag.GeoUnitID WHEN @I_LevelName='Nagar' THEN GNagar.GeoUnitID 
			WHEN @I_LevelName='Shahar' THEN GShahar.GeoUnitID WHEN @I_LevelName='Mandal' THEN GMandal.GeoUnitID
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitID WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitID END) 
        ,(CASE WHEN @I_LevelName='Bhaag' THEN GBhaag.GeoUnitName WHEN @I_LevelName='Nagar' THEN GNagar.GeoUnitName
			WHEN @I_LevelName='Shahar' THEN GShahar.GeoUnitName WHEN @I_LevelName='Mandal' THEN GMandal.GeoUnitName
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitName WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitName END) 
        ,(CASE WHEN @I_LevelName='Bhaag' THEN GBhaag.LevelID WHEN @I_LevelName='Nagar' THEN GNagar.LevelID 
			WHEN @I_LevelName='Shahar' THEN GShahar.LevelID WHEN @I_LevelName='Mandal' THEN GMandal.LevelID
            WHEN @I_LevelName='Graam' THEN GGraam.LevelID WHEN @I_LevelName='Vasti' THEN GVasti.LevelID END) 

	UNION ALL
    
    /* Get Date-wise summary for Children */
	SELECT AbhiyaanVrutta.PraantID
        ,(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GShahar.GeoUnitID,GNagar.GeoUnitID) WHEN @I_LevelName='Nagar' THEN ISNULL(GMandal.GeoUnitID,GVasti.GeoUnitID) 
			WHEN @I_LevelName='Shahar' THEN GNagar.GeoUnitID WHEN @I_LevelName='Mandal' THEN GGraam.GeoUnitID
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitID WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitID END) AS GeoUnitID
        ,(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GShahar.GeoUnitName,GNagar.GeoUnitName) WHEN @I_LevelName='Nagar' THEN ISNULL(GMandal.GeoUnitName,GVasti.GeoUnitName) 
			WHEN @I_LevelName='Shahar' THEN GNagar.GeoUnitName WHEN @I_LevelName='Mandal' THEN GGraam.GeoUnitName
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitName WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitName END) AS GeoUnitName
        ,(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GShahar.LevelID,GNagar.LevelID) WHEN @I_LevelName='Nagar' THEN ISNULL(GMandal.LevelID,GVasti.LevelID) 
			WHEN @I_LevelName='Shahar' THEN GNagar.LevelID WHEN @I_LevelName='Mandal' THEN GGraam.LevelID
            WHEN @I_LevelName='Graam' THEN GGraam.LevelID WHEN @I_LevelName='Vasti' THEN GVasti.LevelID END) AS GeoUnitID
        ,@I_LevelName AS LevelName
        ,0 AS IsParent
		,AbhiyaanVrutta.VruttaDate
		,SUM(ISNULL(HouseCount,0)) AS HouseCount
        ,SUM(XX.ParticipantCount) AS ParticipantCount
        ,SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)) AS TotalAmount
	FROM AbhiyaanVrutta
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
    LEFT JOIN GeoUnitMaster GBhaag ON GBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
    LEFT JOIN GeoUnitMaster GShahar ON GShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
    LEFT JOIN GeoUnitMaster GNagar ON GNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
    LEFT JOIN GeoUnitMaster GMandal ON GMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
    LEFT JOIN GeoUnitMaster GGraam ON GGraam.GeoUnitID=GeoUnitMaster.GeoUnitID 
    LEFT JOIN GeoUnitMaster GVasti ON GVasti.GeoUnitID=GeoUnitMaster.GeoUnitID 
	LEFT JOIN (SELECT AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate
			,COUNT(AbhiyaanAttendance.AbhiyaanParticipantID) AS ParticipantCount
		FROM AbhiyaanAttendance 
		INNER JOIN AbhiyaanParticipant ON AbhiyaanParticipant.AbhiyaanParticipantID=AbhiyaanAttendance.AbhiyaanParticipantID 
		WHERE AbhiyaanAttendance.IsPresent=1 AND AbhiyaanAttendance.AbhiyaanID=@iAbhiyaanID
		GROUP BY AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate) XX 
		ON XX.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND XX.WorkDate=AbhiyaanVrutta.VruttaDate
	WHERE ((@I_LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID) OR
           (@I_LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID) OR
           (@I_LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID) OR
           (@I_LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID) OR
           (@I_LevelName IN ('Graam','Vasti') AND GeoUnitMaster.GeoUnitID=@iGeoUnitID))
		AND (AbhiyaanVrutta.VruttaDate BETWEEN @I_Date7 AND @I_Date1)
	GROUP BY AbhiyaanVrutta.VruttaDate, 
		(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GeoUnitMaster.ParentShaharID,GeoUnitMaster.ParentNagarID)
			WHEN @I_LevelName='Nagar' THEN ISNULL(GeoUnitMaster.ParentMandalID,GeoUnitMaster.GeoUnitID)
            WHEN @I_LevelName='Shahar' THEN GeoUnitMaster.ParentNagarID
            WHEN @I_LevelName='Mandal' THEN GeoUnitMaster.GeoUnitID
            WHEN @I_LevelName IN ('Graam','Vasti') THEN GeoUnitMaster.GeoUnitID END),
			AbhiyaanVrutta.PraantID
        ,(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GShahar.GeoUnitID,GNagar.GeoUnitID) WHEN @I_LevelName='Nagar' THEN ISNULL(GMandal.GeoUnitID,GVasti.GeoUnitID) 
			WHEN @I_LevelName='Shahar' THEN GNagar.GeoUnitID WHEN @I_LevelName='Mandal' THEN GGraam.GeoUnitID
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitID WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitID END) 
        ,(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GShahar.GeoUnitName,GNagar.GeoUnitName) WHEN @I_LevelName='Nagar' THEN ISNULL(GMandal.GeoUnitName,GVasti.GeoUnitName) 
			WHEN @I_LevelName='Shahar' THEN GNagar.GeoUnitName WHEN @I_LevelName='Mandal' THEN GGraam.GeoUnitName
            WHEN @I_LevelName='Graam' THEN GGraam.GeoUnitName WHEN @I_LevelName='Vasti' THEN GVasti.GeoUnitName END)
        ,(CASE WHEN @I_LevelName='Bhaag' THEN ISNULL(GShahar.LevelID,GNagar.LevelID) WHEN @I_LevelName='Nagar' THEN ISNULL(GMandal.LevelID,GVasti.LevelID) 
			WHEN @I_LevelName='Shahar' THEN GNagar.LevelID WHEN @I_LevelName='Mandal' THEN GGraam.LevelID
            WHEN @I_LevelName='Graam' THEN GGraam.LevelID WHEN @I_LevelName='Vasti' THEN GVasti.LevelID END) 
	ORDER BY VruttaDate, IsParent DESC, GeoUnitName;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 24-05-2021
-- Description:	To get Attendance Grid For Web
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAbhiyaanAttendanceGridForWeb]
	@iGeoUnitID INT=NULL,
    @iAbhiyaanID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	DECLARE @LevelID INT,@LevelName NVARCHAR(50);
	SET @LevelID = (Select LevelID From GeoUnitMaster WHERE GeoUnitID = @iGeoUnitID);
    SET @LevelName = (Select LevelName From LevelMaster WHERE LevelID = @LevelID);

	SELECT AbhiyaanParticipant.ParticipantName AS 'Participant Name'
		,ISNULL(ParentMahaanagar.GeoUnitName,'') AS MahaNagar
		,ISNULL(ParentVibhaag.GeoUnitName,'') AS Vibhaag
		,ISNULL(ParentBhaag.GeoUnitName,'') AS Bhaag
		,ISNULL(ParentNagar.GeoUnitName,'') AS Nagar
		,ISNULL(ParentShahar.GeoUnitName,'') AS Shahar
		,ISNULL(ParentMandal.GeoUnitName,'') AS Mandal
		,ISNULL(GeoUnitMaster.GeoUnitName,'') AS 'Vasti/Graam'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-15' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '15-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-16' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '16-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-17' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '17-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-18' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '18-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-19' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '19-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-20' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '20-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-21' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '21-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-22' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '22-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-23' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '23-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-24' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '24-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-25' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '25-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-26' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '26-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-27' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '27-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-28' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '28-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-29' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '29-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-30' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '30-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-01-31' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '31-Jan-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-01' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '01-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-02' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '02-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-03' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '03-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-04' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '04-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-05' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '05-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-06' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '06-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-07' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '07-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-08' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '08-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-09' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '09-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-10' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '10-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-11' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '11-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-12' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '12-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-13' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '13-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-14' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '14-Feb-2021'
		,IIF(MAX(CASE WHEN AbhiyaanAttendance.WorkDate='2021-02-15' THEN IIF(ISNULL(AbhiyaanAttendance.IsPresent,0)=0,0,1) END)=1,'?','-') AS '15-Feb-2021'
		,COUNT(CASE WHEN ISNULL(AbhiyaanAttendance.IsPresent,0) = 1 THEN AbhiyaanParticipant.AbhiyaanParticipantID END) AS TotalDays
	FROM AbhiyaanParticipant
	INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanParticipant.GeoUnitID
    LEFT JOIN GeoUnitMaster ParentMahaanagar ON ParentMahaanagar.GeoUnitID=GeoUnitMaster.ParentMahaanagarID
	LEFT JOIN GeoUnitMaster ParentVibhaag ON ParentVibhaag.GeoUnitID=GeoUnitMaster.ParentVibhaagID
	LEFT JOIN GeoUnitMaster ParentBhaag ON ParentBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
	LEFT JOIN GeoUnitMaster ParentNagar ON ParentNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
	LEFT JOIN GeoUnitMaster ParentShahar ON ParentShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
	LEFT JOIN GeoUnitMaster ParentMandal ON ParentMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
	LEFT JOIN GeoUnitMaster ParentGraam ON ParentGraam.GeoUnitID=GeoUnitMaster.ParentGraamID
	LEFT JOIN GeoUnitMaster ParentVasti ON ParentVasti.GeoUnitID=GeoUnitMaster.ParentVastiID
	LEFT JOIN AbhiyaanAttendance ON AbhiyaanAttendance.AbhiyaanParticipantID=AbhiyaanParticipant.AbhiyaanParticipantID
	WHERE AbhiyaanParticipant.AbhiyaanID = @iAbhiyaanID 
		AND ((@LevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@iGeoUnitID)
			OR (@LevelName='Graam' AND GeoUnitMaster.ParentGraamID=@iGeoUnitID)
			OR (@LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)					
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID
        )
	GROUP BY ParticipantName,ParentMahaanagar.GeoUnitName
		,ParentVibhaag.GeoUnitName
		,ParentBhaag.GeoUnitName
		,ParentNagar.GeoUnitName
		,ParentShahar.GeoUnitName
		,ParentMandal.GeoUnitName
		,GeoUnitMaster.GeoUnitName
	ORDER BY ParentMahaanagar.GeoUnitName,ParentVibhaag.GeoUnitName,ParentBhaag.GeoUnitName,
    ParentNagar.GeoUnitName,ParentShahar.GeoUnitName,ParentMandal.GeoUnitName,GeoUnitMaster.GeoUnitName,ParticipantName;
END
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Amey Karangutkar
-- Create date: 13-05-2021
-- Description:	Geo Units Report For Web
-- ======================================================
ALTER PROCEDURE [dbo].[spGetVruttaDetailedReportForWeb]
	@iGeoUnitID INT=NULL,
    @iAbhiyaanID INT=NULL,
    @iPraantID INT=NULL 
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @LevelID INT,@GenderIDMale INT,@GenderIDFemale INT;
	DECLARE @LevelName NVARCHAR(20);
	 SET @LevelID = (Select LevelID From GeoUnitMaster WHERE GeoUnitID = @iGeoUnitID);
    SET @LevelName = (Select LevelName From LevelMaster WHERE LevelID = @LevelID);
    
    SET @GenderIDMale=(SELECT StaticID FROM StaticMaster WHERE PraantID=@iPraantID AND EntityType='Gender' AND Code='Male');
	SET @GenderIDFemale=(SELECT StaticID FROM StaticMaster WHERE PraantID=@iPraantID AND EntityType='Gender' AND Code='Female');

	SELECT DISTINCT
		 ISNULL(ParentMahaanagar.GeoUnitName,'') AS MahaNagar
		,ISNULL(ParentVibhaag.GeoUnitName,'') AS Vibhaag
		,ISNULL(ParentBhaag.GeoUnitName,'') AS Bhaag
		,ISNULL(ParentNagar.GeoUnitName,'') AS Nagar
		,ISNULL(ParentShahar.GeoUnitName,'') AS Shahar
		,ISNULL(ParentMandal.GeoUnitName,'') AS Mandal
        ,ISNULL(GeoUnitMaster.GeoUnitName,'') AS 'Vasti/Graam'
		,ParentMahaanagar.DisplaySequence,ParentVibhaag.DisplaySequence,ParentBhaag.DisplaySequence,
		ParentNagar.DisplaySequence,ParentShahar.DisplaySequence,ParentMandal.DisplaySequence,GeoUnitMaster.DisplaySequence
		,(SUM(ISNULL(AbhiyaanVrutta.CashOnCoupon,0)) + SUM(ISNULL(AbhiyaanVrutta.CashOnRcpt,0)) + 
        SUM(ISNULL(AbhiyaanVrutta.ChqAmount,0))) AS 'Total'
		,SUM(ISNULL(AbhiyaanVrutta.HouseCount,0)) AS 'Samparkit Homes Count'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-15' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '15-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-16' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '16-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-17' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '17-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-18' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '18-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-19' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '19-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-20' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '20-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-21' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '21-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-22' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '22-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-23' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '23-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-24' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '24-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-25' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '25-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-26' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '26-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-27' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '27-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-28' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '28-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-29' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '29-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-30' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '30-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-01-31' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '31-Jan-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-01' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '01-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-02' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '02-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-03' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '03-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-04' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '04-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-05' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '05-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-06' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '06-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-07' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '07-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-08' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '08-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-09' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '09-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-10' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '10-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-11' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '11-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-12' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '12-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-13' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '13-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-14' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '14-Feb-2021'
		,ISNULL(MAX(CASE WHEN AbhiyaanVrutta.VruttaDate='2021-02-15' THEN 
		CONCAT(
			ISNULL(AbhiyaanVrutta.HouseCount,0),'~'
			,CONVERT(NVARCHAR,ISNULL(XX.MenCount,0)),'~',CONVERT(NVARCHAR,ISNULL(XX.WomenCount,0)),'~'
			,ISNULL(AbhiyaanVrutta.C1,0),'~'
			,ISNULL(AbhiyaanVrutta.C2,0),'~'
			,ISNULL(AbhiyaanVrutta.C3,0),'~'
			,ISNULL(AbhiyaanVrutta.CashOnCoupon,0),'~'
			,CONCAT(CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.ChqRcptCount,0)),'/',
				CONVERT(NVARCHAR,ISNULL(AbhiyaanVrutta.CashRcptCount,0) + 
				ISNULL(AbhiyaanVrutta.ChqRcptCount,0))),'~'
			,ISNULL(AbhiyaanVrutta.CashOnRcpt,0),'~'
			,ISNULL(AbhiyaanVrutta.ChqAmount,0),'~'
			,(ISNULL(AbhiyaanVrutta.CashOnCoupon,0) + ISNULL(AbhiyaanVrutta.CashOnRcpt,0) + ISNULL(AbhiyaanVrutta.ChqAmount,0)),'~') END),'-') AS '15-Feb-2021'
	FROM AbhiyaanVrutta
		INNER JOIN GeoUnitMaster ON GeoUnitMaster.GeoUnitID=AbhiyaanVrutta.GeoUnitID
		LEFT JOIN (SELECT AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate
				,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@GenderIDMale THEN 1 ELSE 0 END) AS MenCount
				,SUM(CASE WHEN AbhiyaanParticipant.GenderID=@GenderIDFemale THEN 1 ELSE 0 END) AS WomenCount
			FROM AbhiyaanAttendance 
			INNER JOIN AbhiyaanParticipant ON AbhiyaanParticipant.AbhiyaanParticipantID=AbhiyaanAttendance.AbhiyaanParticipantID 
			WHERE AbhiyaanAttendance.IsPresent=1 AND AbhiyaanAttendance.AbhiyaanID=1
			GROUP BY AbhiyaanAttendance.GeoUnitID, AbhiyaanAttendance.WorkDate) XX 
			ON XX.GeoUnitID=AbhiyaanVrutta.GeoUnitID AND XX.WorkDate=AbhiyaanVrutta.VruttaDate
		LEFT JOIN GeoUnitMaster ParentMahaanagar ON ParentMahaanagar.GeoUnitID=GeoUnitMaster.ParentMahaanagarID
		LEFT JOIN GeoUnitMaster ParentVibhaag ON ParentVibhaag.GeoUnitID=GeoUnitMaster.ParentVibhaagID
		LEFT JOIN GeoUnitMaster ParentBhaag ON ParentBhaag.GeoUnitID=GeoUnitMaster.ParentBhaagID
		LEFT JOIN GeoUnitMaster ParentNagar ON ParentNagar.GeoUnitID=GeoUnitMaster.ParentNagarID
		LEFT JOIN GeoUnitMaster ParentShahar ON ParentShahar.GeoUnitID=GeoUnitMaster.ParentShaharID
		LEFT JOIN GeoUnitMaster ParentMandal ON ParentMandal.GeoUnitID=GeoUnitMaster.ParentMandalID
		LEFT JOIN GeoUnitMaster ParentGraam ON ParentGraam.GeoUnitID=GeoUnitMaster.ParentGraamID
		LEFT JOIN GeoUnitMaster ParentVasti ON ParentVasti.GeoUnitID=GeoUnitMaster.ParentVastiID
	WHERE  ((@LevelName='Vasti' AND GeoUnitMaster.ParentVastiID=@iGeoUnitID)
			OR (@LevelName='Graam' AND GeoUnitMaster.ParentGraamID=@iGeoUnitID)
			OR (@LevelName='Mandal' AND GeoUnitMaster.ParentMandalID=@iGeoUnitID)
			OR (@LevelName='Shahar' AND GeoUnitMaster.ParentShaharID=@iGeoUnitID)
			OR (@LevelName='Nagar' AND GeoUnitMaster.ParentNagarID=@iGeoUnitID)
			OR (@LevelName='Bhaag' AND GeoUnitMaster.ParentBhaagID=@iGeoUnitID)
			OR (@LevelName='Vibhaag' AND GeoUnitMaster.ParentVibhaagID=@iGeoUnitID)					
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID
        )
	GROUP BY  ISNULL(ParentMahaanagar.GeoUnitName,'') 
		,ISNULL(ParentVibhaag.GeoUnitName,'')
		,ISNULL(ParentBhaag.GeoUnitName,'') 
		,ISNULL(ParentNagar.GeoUnitName,'') 
		,ISNULL(ParentShahar.GeoUnitName,'') 
		,ISNULL(ParentMandal.GeoUnitName,'')
        ,ISNULL(GeoUnitMaster.GeoUnitName,'') 
		,ParentMahaanagar.DisplaySequence,ParentVibhaag.DisplaySequence,ParentBhaag.DisplaySequence,
		ParentNagar.DisplaySequence,ParentShahar.DisplaySequence,ParentMandal.DisplaySequence,GeoUnitMaster.DisplaySequence
	ORDER BY ParentMahaanagar.DisplaySequence,ParentVibhaag.DisplaySequence,ParentBhaag.DisplaySequence,
		ParentNagar.DisplaySequence,ParentShahar.DisplaySequence,ParentMandal.DisplaySequence,GeoUnitMaster.DisplaySequence;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 16-07-2021
-- Description:	For Deleting Swayamsevak Daayitva or Other Daayitva
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSwayamsevakDaayitva]
	@iSwayamsevakDaayitvaID INT =NULL
	,@iSwayamsevakOtherDaayitvaID INT=NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY
		If ISNULL(@iSwayamsevakOtherDaayitvaID,0)!=0
		DELETE FROM SwayamsevakOtherDaayitva WHERE SwayamsevakOtherDaayitvaID=@iSwayamsevakOtherDaayitvaID;

		If ISNULL(@iSwayamsevakDaayitvaID,0)!=0
		DELETE FROM SwayamsevakDaayitva WHERE SwayamsevakDaayitvaID=@iSwayamsevakDaayitvaID;
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 19-07-2021
-- Description:	Getting Sewa Vasti List for a Bhaag
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSewaVastiForApp]
	@iAppUserID INT=NULL
	,@iBhaagID INT=NULL
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iSewaVastiID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	DECLARE @iPraantID INT, @MyDaayitvaLevelName NVARCHAR(50), @MyDaayitvaGeoUnitID INT ;

	SELECT @MyDaayitvaLevelName=LevelName, @MyDaayitvaGeoUnitID=DaayitvaGeoUnitID FROM SwayamsevakDaayitva WITH(NOLOCK) 
	INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1;

	SET @iPraantID=(SELECT PraantID FROM SwayamsevakMaster WHERE SwayamsevakID=@iAppUserID);

	SELECT SewaVastiMaster.SewaVastiID
		,SewaVastiMaster.PraantID
		,SewaVastiMaster.BhaagID
		,Bhaag.GeoUnitName AS BhaagName
		,SewaVastiMaster.ShaharID
		,Shahar.GeoUnitName AS ShaharName
		,SewaVastiMaster.NagarID
		,Nagar.GeoUnitName AS NagarName
		,SewaVastiMaster.SewaVastiName
		,SewaVastiMaster.Population
		,SewaVastiMaster.NecessarySewaTypeIDs
		,SewaVastiMaster.Remark
	FROM SewaVastiMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster Bhaag WITH(NOLOCK) ON Bhaag.GeoUnitID=SewaVastiMaster.BhaagID
	LEFT JOIN GeoUnitMaster Shahar WITH(NOLOCK) ON Shahar.GeoUnitID=SewaVastiMaster.ShaharID
	LEFT JOIN GeoUnitMaster Nagar WITH(NOLOCK) ON Nagar.GeoUnitID=SewaVastiMaster.NagarID
	WHERE (SewaVastiMaster.BhaagID=@iBhaagID OR @iBhaagID IS NULL)
		AND (SewaVastiMaster.ShaharID=@iShaharID OR @iShaharID IS NULL)
		AND (SewaVastiMaster.NagarID=@iNagarID OR @iNagarID IS NULL)
		AND (SewaVastiMaster.SewaVastiID=@iSewaVastiID OR @iSewaVastiID IS NULL)

		AND ((@MyDaayitvaLevelName='Kshetra' AND Bhaag.ParentKshetraID=@MyDaayitvaGeoUnitID)	
			OR (@MyDaayitvaLevelName='Praant' AND Bhaag.ParentPraantID=@MyDaayitvaGeoUnitID)	
			OR (@MyDaayitvaLevelName='Mahaanagar' AND Bhaag.ParentMahaanagarID=@MyDaayitvaGeoUnitID)
			OR (@MyDaayitvaLevelName='Vibhaag' AND Bhaag.ParentVibhaagID=@MyDaayitvaGeoUnitID)
			OR (@MyDaayitvaLevelName='Bhaag' AND SewaVastiMaster.BhaagID=@MyDaayitvaGeoUnitID)
			OR (@MyDaayitvaLevelName='Shahar' AND SewaVastiMaster.ShaharID=@MyDaayitvaGeoUnitID)
			OR (@MyDaayitvaLevelName='Nagar' AND SewaVastiMaster.NagarID=@MyDaayitvaGeoUnitID)
			OR (@MyDaayitvaLevelName='AkhilBhaaratiya' AND Bhaag.ParentAkhilBhaaratiyaID=@MyDaayitvaGeoUnitID)
		)

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 19-07-2021
-- Description:	For Saving Sewa Vasti Details For App
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSewaVastiForApp]
	@iSewaVastiID INT=NULL
	,@iPraantID INT = NULL
	,@iBhaagID INT=NULL
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iSewaVastiName NVARCHAR(100)=NULL
	,@iPopulation NVARCHAR(50) = NULL
	,@iNecessarySewaTypeIDs NVARCHAR(50)=NULL
	,@iRemark NVARCHAR(100) = NULL
	,@iModifiedBy INT = NULL
	,@oSewaVastiID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	

	IF(@iSewaVastiID > 0) 
	BEGIN
		UPDATE SewaVastiMaster SET
			BhaagID=@iBhaagID
			,ShaharID=@iShaharID
			,NagarID=@iNagarID
			,SewaVastiName=@iSewaVastiName
			,Population=@iPopulation
			,NecessarySewaTypeIDs=@iNecessarySewaTypeIDs
			,Remark=@iRemark
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE SewaVastiMaster.SewaVastiID=@iSewaVastiID;

		SET @oSewaVastiID=@iSewaVastiID;
	END
	ELSE
	BEGIN

		INSERT INTO SewaVastiMaster(
			PraantID
			,BhaagID
			,ShaharID
			,NagarID
			,SewaVastiName
			,Population
			,NecessarySewaTypeIDs
			,Remark
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iBhaagID
			,@iShaharID
			,@iNagarID
			,@iSewaVastiName
			,@iPopulation
			,@iNecessarySewaTypeIDs
			,@iRemark
			,@iModifiedBy            
		);
        
		SET @oSewaVastiID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 19-07-2021
-- Description:	For Deleting Sewa Vasti
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSewaVastiForApp]
	@iSewaVastiID INT =NULL
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	
		DELETE FROM SewaVastiMaster WHERE SewaVastiID=@iSewaVastiID;

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 08-11-2021
-- Description:	Getting SwayamsevakTransfer data For APP GRID
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakTransferForAppGrid]
	@iAppUserID INT
	,@iSourceBhaagID INT=NULL
	,@iDestinationBhaagID INT=NULL
	,@iSearchString NVARCHAR(100)=NULL
	,@iFromDateStr NVARCHAR(10)=NULL
	,@iToDateStr NVARCHAR(10)=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	--DECLARE @iAppUserID INT=81,@iSourceBhaagID INT=91,@iDestinationBhaagID INT=89,@iSearchString NVARCHAR(100)=''
	--	,@iFromDateStr NVARCHAR(10)='01-11-2021',@iToDateStr NVARCHAR(10)=NULL

	DECLARE @iPraantID INT, @iMyDaayitvaGeoUnitID INT, @iDaayitvaForIDSangha INT, @iMyDaayitvaLevelID INT, @iMyDaayitvaLevelName NVARCHAR(50);
	DECLARE @fromDate DATE=GETDATE(), @toDate DATE=GETDATE(), @iMyDaayitvaBhaagID INT;
	DECLARE @Marathi INT, @Hindi INT, @PrefLangID INT;

	SELECT @iPraantID=PraantID, @PrefLangID=PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	SET @iDaayitvaForIDSangha=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@iPraantID AND EntityType='DaayitvaFor' AND Code='Sangha');

	SELECT @iMyDaayitvaLevelID=SwayamsevakDaayitva.LevelID, @iMyDaayitvaLevelName=LevelName, @iMyDaayitvaGeoUnitID=DaayitvaGeoUnitID 
	FROM SwayamsevakDaayitva WITH(NOLOCK) 
	INNER JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID
	WHERE SwayamsevakDaayitva.SwayamsevakID=@iAppUserID AND SwayamsevakDaayitva.IsActive=1 
		AND SwayamsevakDaayitva.IsCurrent=1;

	IF @iMyDaayitvaLevelID<7
		SET @iMyDaayitvaBhaagID=(SELECT ParentBhaagID FROM GeoUnitMaster WITH(NOLOCK) WHERE GeoUnitID=@iMyDaayitvaGeoUnitID);

	-- @iFromDateStr and @iToDateStr should be in DD/MM/YYYY format
	IF ISNULL(@iFromDateStr,'')!=''
		SET @fromDate=CONVERT(DATE,CONCAT(SUBSTRING(@iFromDateStr,7,4), '-', SUBSTRING(@iFromDateStr,4,2), '-', SUBSTRING(@iFromDateStr,1,2)));
	IF ISNULL(@iToDateStr,'')!=''
		SET @toDate=CONVERT(DATE,CONCAT(SUBSTRING(@iToDateStr,7,4), '-', SUBSTRING(@iToDateStr,4,2), '-', SUBSTRING(@iToDateStr,1,2)));

	SELECT SwayamsevakTransfer.SwayamsevakTransferID
		,SwayamsevakTransfer.SwayamsevakID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakTransfer.SourceBhaagID
		,(CASE WHEN @PrefLangID=@Hindi THEN SourceBhaag.GeoUnitNameHindi
			WHEN @PrefLangID=@Marathi THEN SourceBhaag.GeoUnitNameMarathi
			ELSE SourceBhaag.GeoUnitName END) AS SourceBhaagName
		,SwayamsevakTransfer.SourceLinkedGeoUnitID
		,SwayamsevakTransfer.DestinationBhaagID
		,(CASE WHEN @PrefLangID=@Hindi THEN DestinationBhaag.GeoUnitNameHindi
			WHEN @PrefLangID=@Marathi THEN DestinationBhaag.GeoUnitNameMarathi
			ELSE DestinationBhaag.GeoUnitName END) AS DestinationBhaagName
		,SwayamsevakTransfer.DestinationLinkedGeoUnitID
		,SwayamsevakTransfer.StatusID
		,StaticMaster.CodeForDisplay AS StatusCode
		,SwayamsevakTransfer.TransferInitiatedDate
		,SwayamsevakTransfer.TransferCompleteDate
		,SwayamsevakTransfer.Remark
	FROM SwayamsevakTransfer WITH(NOLOCK)
	INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=SwayamsevakTransfer.SwayamsevakID
	INNER JOIN GeoUnitMaster SourceBhaag WITH(NOLOCK) ON SourceBhaag.GeoUnitID=SwayamsevakTransfer.SourceBhaagID
	INNER JOIN GeoUnitMaster DestinationBhaag WITH(NOLOCK) ON DestinationBhaag.GeoUnitID=SwayamsevakTransfer.DestinationBhaagID
	LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=SwayamsevakTransfer.StatusID AND StaticMaster.EntityType='SwayamsevakTransferStatus'
	WHERE (SwayamsevakMaster.FullName LIKE '%'+@iSearchString+'%' OR
		SwayamsevakMaster.MobileNumber LIKE '%'+@iSearchString+'%' OR ISNULL(@iSearchString,'')='')
		AND (SwayamsevakTransfer.SourceBhaagID=@iSourceBhaagID OR @iSourceBhaagID IS NULL)
		AND (SwayamsevakTransfer.DestinationBhaagID=@iDestinationBhaagID OR @iDestinationBhaagID IS NULL)
		AND (SwayamsevakTransfer.TransferInitiatedDate BETWEEN @fromDate AND @toDate)
		AND ((SwayamsevakTransfer.TransferCompleteDate BETWEEN @fromDate AND @toDate) OR SwayamsevakTransfer.TransferCompleteDate IS NULL)

		AND ((@iMyDaayitvaLevelName='Kshetra' AND @iMyDaayitvaGeoUnitID IN (SourceBhaag.ParentKshetraID,DestinationBhaag.ParentKshetraID)) 
			OR (@iMyDaayitvaLevelName='Praant' AND @iMyDaayitvaGeoUnitID IN (SourceBhaag.ParentPraantID,DestinationBhaag.ParentPraantID))
			OR (@iMyDaayitvaLevelName='Mahaanagar' AND @iMyDaayitvaGeoUnitID IN (SourceBhaag.ParentMahaanagarID,DestinationBhaag.ParentMahaanagarID))
			OR (@iMyDaayitvaLevelName='Vibhaag' AND @iMyDaayitvaGeoUnitID IN (SourceBhaag.ParentVibhaagID,DestinationBhaag.ParentVibhaagID))
			OR (@iMyDaayitvaLevelName='Bhaag' AND @iMyDaayitvaGeoUnitID IN (SourceBhaag.GeoUnitID,DestinationBhaag.GeoUnitID))
			OR (@iMyDaayitvaLevelName IN ('Shahar','Nagar','Mandal','Graam','Vasti','Shaakhaa') 
				AND @iMyDaayitvaBhaagID IN (SourceBhaag.GeoUnitID,DestinationBhaag.GeoUnitID))
		);

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 12-11-2021
-- Description:	Getting SwayamsevakTransfer data For APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSwayamsevakTransferDetailsForApp]
	@iAppUserID INT
	,@iSwayamsevakTransferID INT=NULL
	,@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;
	--DECLARE @iAppUserID INT=81,@iSwayamsevakTransferID INT=Null,@iSwayamsevakID INT=187

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT, @InitiatedStatusID INT, @InitiatedStatusCode NVARCHAR(20);

	SELECT @PraantID=PraantID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID;
	SELECT @InitiatedStatusID=StaticID, @InitiatedStatusCode=Code FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='SwayamsevakTransferStatus' AND Code='Initiated';
	SELECT @PraantID=PraantID, @PrefLangID=PreferredLanguageID FROM SwayamsevakMaster WITH(NOLOCK) WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	IF ISNULL(@iSwayamsevakTransferID,0)!=0
		SELECT SwayamsevakTransfer.SwayamsevakTransferID
			,SwayamsevakTransfer.SwayamsevakID
			,SwayamsevakMaster.FullName
			,SwayamsevakMaster.MobileNumber
			,SwayamsevakMaster.Email
			,SwayamsevakTransfer.SourceBhaagID
			,(CASE WHEN @PrefLangID=@Hindi THEN SourceBhaag.GeoUnitNameHindi
				WHEN @PrefLangID=@Marathi THEN SourceBhaag.GeoUnitNameMarathi
				ELSE SourceBhaag.GeoUnitName END) AS SourceBhaagName
			,SwayamsevakTransfer.SourceLinkedGeoUnitID
			,SwayamsevakTransfer.DestinationBhaagID
			,(CASE WHEN @PrefLangID=@Hindi THEN DestinationBhaag.GeoUnitNameHindi
				WHEN @PrefLangID=@Marathi THEN DestinationBhaag.GeoUnitNameMarathi
				ELSE DestinationBhaag.GeoUnitName END) AS DestinationBhaagName
			,SwayamsevakTransfer.DestinationLinkedGeoUnitID
			,SwayamsevakTransfer.StatusID
			,StaticMaster.Code AS StatusCode
			,SwayamsevakTransfer.TransferInitiatedDate
			,SwayamsevakTransfer.TransferCompleteDate
			,SwayamsevakTransfer.Remark
			,(CASE WHEN DestinationLinkedGeoUnit.LevelID=2 THEN DestinationLinkedGeoUnit.GeoUnitID ELSE NULL END) AS VastiID
			,(CASE WHEN DestinationLinkedGeoUnit.LevelID=3 THEN DestinationLinkedGeoUnit.GeoUnitID ELSE NULL END) AS GraamID
			,DestinationLinkedGeoUnit.ParentShaharID AS ShaharID
			,DestinationLinkedGeoUnit.ParentMandalID AS MandalID
			,DestinationLinkedGeoUnit.ParentNagarID AS NagarID
		FROM SwayamsevakTransfer WITH(NOLOCK)
		INNER JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=SwayamsevakTransfer.SwayamsevakID
		INNER JOIN GeoUnitMaster SourceBhaag WITH(NOLOCK) ON SourceBhaag.GeoUnitID=SwayamsevakTransfer.SourceBhaagID
		INNER JOIN GeoUnitMaster DestinationBhaag WITH(NOLOCK) ON DestinationBhaag.GeoUnitID=SwayamsevakTransfer.DestinationBhaagID
		LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=SwayamsevakTransfer.StatusID AND StaticMaster.EntityType='SwayamsevakTransferStatus'
		LEFT JOIN GeoUnitMaster DestinationLinkedGeoUnit WITH(NOLOCK) ON DestinationLinkedGeoUnit.GeoUnitID=SwayamsevakTransfer.DestinationLinkedGeoUnitID
		WHERE SwayamsevakTransfer.SwayamsevakTransferID=@iSwayamsevakTransferID
	ELSE
		SELECT TOP 1 SwayamsevakTransfer.SwayamsevakTransferID
			,SwayamsevakMaster.SwayamsevakID
			,SwayamsevakMaster.FullName
			,SwayamsevakMaster.MobileNumber
			,SwayamsevakMaster.Email
			,ISNULL(SwayamsevakTransfer.SourceBhaagID,SourceLinkedGeoUnit.ParentBhaagID) AS SourceBhaagID
			,(CASE WHEN @PrefLangID=@Hindi THEN SourceBhaag.GeoUnitNameHindi
					WHEN @PrefLangID=@Marathi THEN SourceBhaag.GeoUnitNameMarathi
					ELSE SourceBhaag.GeoUnitName END) AS SourceBhaagName
			,ISNULL(SwayamsevakTransfer.SourceLinkedGeoUnitID,SwayamsevakMaster.LinkedGeoUnitID) AS SourceLinkedGeoUnitID
			,SwayamsevakTransfer.DestinationBhaagID
			,(CASE WHEN @PrefLangID=@Hindi THEN DestinationBhaag.GeoUnitNameHindi
					WHEN @PrefLangID=@Marathi THEN DestinationBhaag.GeoUnitNameMarathi
					ELSE DestinationBhaag.GeoUnitName END) AS DestinationBhaagName
			,SwayamsevakTransfer.DestinationLinkedGeoUnitID
			,@InitiatedStatusID StatusID
			,@InitiatedStatusCode AS StatusCode
			,ISNULL(SwayamsevakTransfer.TransferInitiatedDate,GETDATE()) AS TransferInitiatedDate
			,null AS TransferCompleteDate
			,SwayamsevakTransfer.Remark
			,(CASE WHEN DestinationLinkedGeoUnit.LevelID=2 THEN DestinationLinkedGeoUnit.GeoUnitID ELSE NULL END) AS VastiID
			,(CASE WHEN DestinationLinkedGeoUnit.LevelID=3 THEN DestinationLinkedGeoUnit.GeoUnitID ELSE NULL END) AS GraamID
			,DestinationLinkedGeoUnit.ParentShaharID AS ShaharID
			,DestinationLinkedGeoUnit.ParentMandalID AS MandalID
			,DestinationLinkedGeoUnit.ParentNagarID AS NagarID
		FROM SwayamsevakMaster WITH(NOLOCK)
		LEFT JOIN SwayamsevakTransfer WITH(NOLOCK) ON SwayamsevakTransfer.SwayamsevakID=SwayamsevakMaster.SwayamsevakID
			AND SwayamsevakTransfer.StatusID=@InitiatedStatusID
		INNER JOIN GeoUnitMaster SourceLinkedGeoUnit WITH(NOLOCK) ON SourceLinkedGeoUnit.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
		LEFT JOIN GeoUnitMaster SourceBhaag WITH(NOLOCK) ON SourceBhaag.GeoUnitID=SourceLinkedGeoUnit.ParentBhaagID
		LEFT JOIN GeoUnitMaster DestinationBhaag WITH(NOLOCK) ON DestinationBhaag.GeoUnitID=SwayamsevakTransfer.DestinationBhaagID
		LEFT JOIN GeoUnitMaster DestinationLinkedGeoUnit WITH(NOLOCK) ON DestinationLinkedGeoUnit.GeoUnitID=SwayamsevakTransfer.DestinationLinkedGeoUnitID
		WHERE SwayamsevakMaster.SwayamsevakID=@iSwayamsevakID 
		ORDER BY SwayamsevakTransfer.TransferInitiatedDate DESC

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 11-11-2021
-- Description:	For Deleting Swayamsevak Transfer Record
-- ======================================================
ALTER PROCEDURE [dbo].[spDeleteSwayamsevakTransferForApp]
	@iSwayamsevakTransferID INT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY

		DELETE FROM SwayamsevakTransfer WHERE SwayamsevakTransferID=@iSwayamsevakTransferID;

	END TRY
	BEGIN CATCH
	IF @@TRANCOUNT>0
		ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 16-11-2021
-- Description:	For Saving Swayamsevak Transfer
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSwayamsevakTransferForApp]
	@iSwayamsevakTransferID INT =NULL
	,@iSwayamsevakID INT=NULL
	,@iSourceBhaagID INT =NULL
	,@iSourceLinkedGeoUnitID INT=NULL
	,@iDestinationBhaagID INT=NULL
	,@iDestinationLinkedGeoUnitID INT=NULL
	,@iStatusID INT=NULL
	,@iRemark NVARCHAR(50)=NULL
	,@iModifiedBy INT=NULL
	,@oSwayamsevakTransferID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY	

	DECLARE @currentCompleteDate DATE, @statusIDComplete INT, @swayamsevakID INT;

	SELECT @statusIDComplete=StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=1 AND EntityType='SwayamsevakTransferStatus' 
		AND Code='Complete' AND IsActive=1;
	SET @oSwayamsevakTransferID=ISNULL(@iSwayamsevakTransferID,0);

	BEGIN TRANSACTION

	IF ISNULL(@iSwayamsevakTransferID,0)!=0 
	BEGIN
		SELECT @currentCompleteDate=TransferCompleteDate, @swayamsevakID=SwayamsevakID 
		FROM SwayamsevakTransfer WITH(NOLOCK) 
		WHERE SwayamsevakTransferID=@iSwayamsevakTransferID;

		-- Update Swayamsevak Transfer
		UPDATE SwayamsevakTransfer SET
			DestinationBhaagID=@iDestinationBhaagID
			,DestinationLinkedGeoUnitID=@iDestinationLinkedGeoUnitID
			,StatusID=@iStatusID
			,TransferCompleteDate=
				(CASE WHEN @currentCompleteDate IS NOT NULL THEN @currentCompleteDate
					WHEN @currentCompleteDate IS NULL AND @iStatusID=@statusIDComplete THEN GETDATE()
					ELSE NULL
				END)
			,Remark=@iRemark
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SwayamsevakTransferID=@iSwayamsevakTransferID;

		-- Update SwayamsevakMaster when new Status=Complete
		UPDATE SwayamsevakMaster SET 
			LinkedGeoUnitID=@iDestinationLinkedGeoUnitID
			,LinkedShaakhaaID=null
		FROM SwayamsevakMaster
		WHERE SwayamsevakID=@swayamsevakID
			AND @iStatusID=@statusIDComplete AND @iDestinationLinkedGeoUnitID IS NOT NULL

	END
	ELSE
	BEGIN
		INSERT INTO SwayamsevakTransfer(
			SwayamsevakID
			,SourceBhaagID
			,SourceLinkedGeoUnitID
			,DestinationBhaagID
			,StatusID
			,TransferInitiatedDate
			,Remark
			,ModifiedBy
			,ModifiedDate) 
		VALUES (@iSwayamsevakID
			,@iSourceBhaagID
			,@iSourceLinkedGeoUnitID
			,@iDestinationBhaagID
			,@iStatusID
			,GETDATE()
			,@iRemark
			,@iModifiedBy
			,GETDATE());
        
		SET @oSwayamsevakTransferID=SCOPE_IDENTITY();

	END

	COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 08-12-2021
-- Description:	For Getting Nidhi Sankalan Participant/Vishesh Vyakti Vrutta
-- ======================================================
ALTER PROCEDURE [dbo].[spGetNidhiSankalanParticipantVisheshVyaktiForApp]
	@iGeoUnitID INT=NULL
	,@iParticipantOrVisheshVyakti NVARCHAR(20)=NULL
	,@iSearchString NVARCHAR(100)=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	IF @iParticipantOrVisheshVyakti='Participant'
		SELECT GeoUnitMaster.GeoUnitName
			,AbhiyaanParticipant.ParticipantName AS PersonName
			,AbhiyaanParticipant.MobileNumber
			,AbhiyaanParticipant.GenderID
			,StaticMaster.CodeForDisplay AS GenderCode
			,NULL AS CategoryID
			,NULL AS CategoryCode
			,NULL AS Remark
			,NULL AS CreatedBy
		FROM AbhiyaanParticipant WITH(NOLOCK)
		INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=AbhiyaanParticipant.GeoUnitID
		LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=AbhiyaanParticipant.GenderID
		WHERE AbhiyaanParticipant.AbhiyaanID=1 
			AND (AbhiyaanParticipant.GeoUnitID=@iGeoUnitID 
				OR GeoUnitMaster.ParentVibhaagID=@iGeoUnitID
				OR GeoUnitMaster.ParentBhaagID=@iGeoUnitID
				OR GeoUnitMaster.ParentNagarID=@iGeoUnitID
				OR GeoUnitMaster.ParentShaharID=@iGeoUnitID
				OR GeoUnitMaster.ParentMandalID=@iGeoUnitID
				OR @iGeoUnitID IS NULL)
			AND (AbhiyaanParticipant.ParticipantName LIKE '%' + @iSearchString + '%'
				OR AbhiyaanParticipant.MobileNumber LIKE '%' + @iSearchString + '%'
				OR ISNULL(@iSearchString,'')='')
		ORDER BY GeoUnitMaster.GeoUnitName, AbhiyaanParticipant.ParticipantName
	ELSE
		SELECT GeoUnitMaster.GeoUnitName
			,VisheshVyaktiMaster.VisheshVyaktiName AS PersonName
			,VisheshVyaktiMaster.MobileNumber
			,NULL AS GenderID
			,NULL AS GenderCode
			,VisheshVyaktiMaster.VisheshVyaktiCategoryID AS CategoryID
			,StaticMaster.CodeForDisplay AS CategoryCode
			,VisheshVyaktiMaster.Remark
			,SwayamsevakMaster.FullName AS CreatedByName
		FROM VisheshVyaktiMaster WITH(NOLOCK)
		INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=VisheshVyaktiMaster.GeoUnitID
		LEFT JOIN StaticMaster WITH(NOLOCK) ON StaticMaster.StaticID=VisheshVyaktiMaster.VisheshVyaktiCategoryID
		LEFT JOIN SwayamsevakMaster WITH(NOLOCK) ON SwayamsevakMaster.SwayamsevakID=VisheshVyaktiMaster.CreatedBy
		WHERE (VisheshVyaktiMaster.GeoUnitID=@iGeoUnitID 
				OR GeoUnitMaster.ParentVibhaagID=@iGeoUnitID
				OR GeoUnitMaster.ParentBhaagID=@iGeoUnitID
				OR GeoUnitMaster.ParentNagarID=@iGeoUnitID
				OR GeoUnitMaster.ParentShaharID=@iGeoUnitID
				OR GeoUnitMaster.ParentMandalID=@iGeoUnitID
				OR @iGeoUnitID IS NULL)
			AND (VisheshVyaktiMaster.VisheshVyaktiName LIKE '%' + @iSearchString + '%'
				OR VisheshVyaktiMaster.MobileNumber LIKE '%' + @iSearchString + '%'
				OR ISNULL(@iSearchString,'')='')
		ORDER BY GeoUnitMaster.GeoUnitName, VisheshVyaktiMaster.VisheshVyaktiName
END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 05-03-2022
-- Description:	For Getting Sankalp And KaaryaSthiti Info
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSankalpAndKaaryaSthitiForApp]
	@iAppUserID INT
	,@iGeoUnitID INT=NULL
	,@iSankalpYear INT=NULL
	,@iKaaryaSthitiMonth INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	SELECT *
		,GeoUnitMaster.GeoUnitName
		,ISNULL(SankalpControl.IsSankalpOpen,0) AS IsSankalpOpen
	FROM SankalpMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SankalpMaster.GeoUnitID
	LEFT JOIN SankalpControl WITH(NOLOCK) ON SankalpControl.SankalpYear=SankalpMaster.SankalpYear
	WHERE SankalpMaster.GeoUnitID=@iGeoUnitID
		AND SankalpMaster.SankalpYear=@iSankalpYear;

	SELECT *
		,GeoUnitMaster.GeoUnitName
	FROM KaaryaSthiti WITH(NOLOCK)
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=KaaryaSthiti.GeoUnitID
	WHERE KaaryaSthiti.GeoUnitID=@iGeoUnitID AND KaaryaSthiti.KaaryaSthitiYear=@iSankalpYear
		AND KaaryaSthiti.KaaryaSthitiMonth=@iKaaryaSthitiMonth;

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 05-03-2022
-- Description:	For Getting Sankalp Info
-- ======================================================
ALTER PROCEDURE [dbo].[spGetSankalpMasterForApp]
	@iAppUserID INT
	,@iGeoUnitID INT=NULL
	,@iSankalpYear INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	SELECT *
		,GeoUnitMaster.GeoUnitName
		,ISNULL(SankalpControl.IsSankalpOpen,0) AS IsSankalpOpen
	FROM SankalpMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SankalpMaster.GeoUnitID
	LEFT JOIN SankalpControl WITH(NOLOCK) ON SankalpControl.SankalpYear=SankalpMaster.SankalpYear
	WHERE SankalpMaster.GeoUnitID=@iGeoUnitID
		AND SankalpMaster.SankalpYear=@iSankalpYear;

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 05-03-2022
-- Description:	For Getting KaaryaSthiti Info
-- ======================================================
ALTER PROCEDURE [dbo].[spGetKaaryaSthitiForApp]
	@iAppUserID INT
	,@iGeoUnitID INT=NULL
	,@iKaaryaSthitiYear INT=NULL
	,@iKaaryaSthitiMonth INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	SELECT *
		,GeoUnitMaster.GeoUnitName
	FROM KaaryaSthiti WITH(NOLOCK)
	INNER JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=KaaryaSthiti.GeoUnitID
	WHERE KaaryaSthiti.GeoUnitID=@iGeoUnitID AND KaaryaSthiti.KaaryaSthitiYear=@iKaaryaSthitiYear
		AND KaaryaSthiti.KaaryaSthitiMonth=@iKaaryaSthitiMonth;

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 05-03-2022
-- Description:	For Saving Sankalp Info
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveSankalpForApp]
	@iSankalpID INT
	,@iGeoUnitID INT=NULL
	,@iSankalpYear INT=NULL
	,@iVastiHasShaakhaaS INT=NULL
	,@iVastiHasSaaptaahikS INT=NULL
	,@iVastiHasMaasikS INT=NULL
	,@iVastiHasGatividhiS INT=NULL
	,@iGraamHasShaakhaaS INT=NULL
	,@iGraamHasSaaptaahikS INT=NULL
	,@iGraamHasMaasikS INT=NULL
	,@iGraamHasGatividhiS INT=NULL
	,@iMandalHasShaakhaaS INT=NULL
	,@iMandalHasSaaptaahikS INT=NULL
	,@iMandalHasMaasikS INT=NULL
	,@iMandalHasGatividhiS INT=NULL
	,@iSVShaakhaaCountS INT=NULL
	,@iMVShaakhaaCountS INT=NULL
	,@iTVShaakhaaCountS INT=NULL
	,@iPVShaakhaaCountS INT=NULL
	,@iSVSaaptaahikCountS INT=NULL
	,@iMVSaaptaahikCountS INT=NULL
	,@iTVSaaptaahikCountS INT=NULL
	,@iPVSaaptaahikCountS INT=NULL
	,@iMaasikCountS INT=NULL
	,@iMandaliCountS INT=NULL
	,@iPKAShaakhaaCountS INT=NULL
	,@iSKAShaakhaaCountS INT=NULL
	,@iSWAShaakhaaCountS INT=NULL
	,@iPKASaaptaahikCountS INT=NULL
	,@iSKASaaptaahikCountS INT=NULL
	,@iSWASaaptaahikCountS INT=NULL
	,@iPKAMaasikCountS INT=NULL
	,@iSKAMaasikCountS INT=NULL
	,@iSWAMaasikCountS INT=NULL
	,@iPKAGatividhiCountS INT=NULL
	,@iSKAGatividhiCountS INT=NULL
	,@iSWAGatividhiCountS INT=NULL
	,@iModifiedBy INT=NULL
	,@oSankalpID INT OUTPUT
AS
BEGIN
	SET NOCOUNT ON;

	IF EXISTS (SELECT 1 FROM SankalpMaster WITH(NOLOCK) WHERE SankalpYear=@iSankalpYear
		AND GeoUnitID=@iGeoUnitID) 
	BEGIN
		UPDATE SankalpMaster SET
			GeoUnitID=@iGeoUnitID
			,SankalpYear=@iSankalpYear
			,VastiHasShaakhaaS=@iVastiHasShaakhaaS
			,VastiHasSaaptaahikS=@iVastiHasSaaptaahikS
			,VastiHasMaasikS=@iVastiHasMaasikS
			,VastiHasGatividhiS=@iVastiHasGatividhiS
			,GraamHasShaakhaaS=@iGraamHasShaakhaaS
			,GraamHasSaaptaahikS=@iGraamHasSaaptaahikS
			,GraamHasMaasikS=@iGraamHasMaasikS
			,GraamHasGatividhiS=@iGraamHasGatividhiS
			,MandalHasShaakhaaS=@iMandalHasShaakhaaS
			,MandalHasSaaptaahikS=@iMandalHasSaaptaahikS
			,MandalHasMaasikS=@iMandalHasMaasikS
			,MandalHasGatividhiS=@iMandalHasGatividhiS
			,SVShaakhaaCountS=@iSVShaakhaaCountS
			,MVShaakhaaCountS=@iMVShaakhaaCountS
			,TVShaakhaaCountS=@iTVShaakhaaCountS
			,PVShaakhaaCountS=@iPVShaakhaaCountS
			,SVSaaptaahikCountS=@iSVSaaptaahikCountS
			,MVSaaptaahikCountS=@iMVSaaptaahikCountS
			,TVSaaptaahikCountS=@iTVSaaptaahikCountS
			,PVSaaptaahikCountS=@iPVSaaptaahikCountS
			,MaasikCountS=@iMaasikCountS
			,MandaliCountS=@iMandaliCountS
			,PKAShaakhaaCountS=@iPKAShaakhaaCountS
			,SKAShaakhaaCountS=@iSKAShaakhaaCountS
			,SWAShaakhaaCountS=@iSWAShaakhaaCountS
			,PKASaaptaahikCountS=@iPKASaaptaahikCountS
			,SKASaaptaahikCountS=@iSKASaaptaahikCountS
			,SWASaaptaahikCountS=@iSWASaaptaahikCountS
			,PKAMaasikCountS=@iPKAMaasikCountS
			,SKAMaasikCountS=@iSKAMaasikCountS
			,SWAMaasikCountS=@iSWAMaasikCountS
			,PKAGatividhiCountS=@iPKAGatividhiCountS
			,SKAGatividhiCountS=@iSKAGatividhiCountS
			,SWAGatividhiCountS=@iSWAGatividhiCountS
			,ModifiedBy=@iModifiedBy
			,ModifiedDate=GETDATE()
		WHERE SankalpYear=@iSankalpYear	AND GeoUnitID=@iGeoUnitID; 

		SET @oSankalpID=(SELECT SankalpID FROM SankalpMaster WITH(NOLOCK) WHERE SankalpYear=@iSankalpYear
		AND GeoUnitID=@iGeoUnitID);
	END
	ELSE
	BEGIN
		INSERT INTO SankalpMaster(
			GeoUnitID
			,SankalpYear
			,VastiHasShaakhaaS
			,VastiHasSaaptaahikS
			,VastiHasMaasikS
			,VastiHasGatividhiS
			,GraamHasShaakhaaS
			,GraamHasSaaptaahikS
			,GraamHasMaasikS
			,GraamHasGatividhiS
			,MandalHasShaakhaaS
			,MandalHasSaaptaahikS
			,MandalHasMaasikS
			,MandalHasGatividhiS
			,SVShaakhaaCountS
			,MVShaakhaaCountS
			,TVShaakhaaCountS
			,PVShaakhaaCountS
			,SVSaaptaahikCountS
			,MVSaaptaahikCountS
			,TVSaaptaahikCountS
			,PVSaaptaahikCountS
			,MaasikCountS
			,MandaliCountS
			,PKAShaakhaaCountS
			,SKAShaakhaaCountS
			,SWAShaakhaaCountS
			,PKASaaptaahikCountS
			,SKASaaptaahikCountS
			,SWASaaptaahikCountS
			,PKAMaasikCountS
			,SKAMaasikCountS
			,SWAMaasikCountS
			,PKAGatividhiCountS
			,SKAGatividhiCountS
			,SWAGatividhiCountS
			,ModifiedBy
		)
		VALUES(
			@iGeoUnitID
			,@iSankalpYear
			,@iVastiHasShaakhaaS
			,@iVastiHasSaaptaahikS
			,@iVastiHasMaasikS
			,@iVastiHasGatividhiS
			,@iGraamHasShaakhaaS
			,@iGraamHasSaaptaahikS
			,@iGraamHasMaasikS
			,@iGraamHasGatividhiS
			,@iMandalHasShaakhaaS
			,@iMandalHasSaaptaahikS
			,@iMandalHasMaasikS
			,@iMandalHasGatividhiS
			,@iSVShaakhaaCountS
			,@iMVShaakhaaCountS
			,@iTVShaakhaaCountS
			,@iPVShaakhaaCountS
			,@iSVSaaptaahikCountS
			,@iMVSaaptaahikCountS
			,@iTVSaaptaahikCountS
			,@iPVSaaptaahikCountS
			,@iMaasikCountS
			,@iMandaliCountS
			,@iPKAShaakhaaCountS
			,@iSKAShaakhaaCountS
			,@iSWAShaakhaaCountS
			,@iPKASaaptaahikCountS
			,@iSKASaaptaahikCountS
			,@iSWASaaptaahikCountS
			,@iPKAMaasikCountS
			,@iSKAMaasikCountS
			,@iSWAMaasikCountS
			,@iPKAGatividhiCountS
			,@iSKAGatividhiCountS
			,@iSWAGatividhiCountS
			,@iModifiedBy
		);
        
		SET @oSankalpID=SCOPE_IDENTITY()
	END

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:		Vinay Soman
-- Create date: 19-07-2022
-- Description:	For Updating Bhaugolik Vistaar Data by Shaakhaa
-- ======================================================
ALTER PROCEDURE [dbo].[spUpdateBhaugolikVistaarByShaakhaa]
	@iGeoUnitID INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @freqDaily INT, @freqWeekly INT, @freqMonthly INT, @parentNagarID INT, @parentShaharID INT
	DECLARE @parentMandalID INT, @parentGraamID INT, @parentVastiID INT
	SELECT @freqDaily=StaticID FROM StaticMaster WITH(NOLOCK) WHERE EntityType='ShaakhaaFrequency' AND Code='Daily';
	SELECT @freqWeekly=StaticID FROM StaticMaster WITH(NOLOCK) WHERE EntityType='ShaakhaaFrequency' AND Code='Weekly';
	SELECT @freqMonthly=StaticID FROM StaticMaster WITH(NOLOCK) WHERE EntityType='ShaakhaaFrequency' AND Code='Monthly';
	SELECT @parentNagarID=ParentNagarID, @parentShaharID=ParentShaharID, @parentMandalID=ParentMandalID
		,@parentGraamID=ParentGraamID, @parentVastiID=ParentVastiID
	FROM GeoUnitMaster WITH(NOLOCK) 
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID;

		BEGIN TRY	
	/* Nagar */
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsShaakhaaYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentNagarID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqDaily AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=6 AND GeoUnitMaster.GeoUnitID=@parentNagarID
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsSaaptaahikYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentNagarID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqWeekly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=6 AND GeoUnitMaster.GeoUnitID=@parentNagarID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsMandaliYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentNagarID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqMonthly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=6 AND GeoUnitMaster.GeoUnitID=@parentNagarID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
		AND ISNULL(GeoUnitMaster.IsSaaptaahikYukta,0)=0

	/* Shahar */
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsShaakhaaYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentShaharID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqDaily AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=5 AND GeoUnitMaster.GeoUnitID=@parentShaharID
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsSaaptaahikYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentShaharID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqWeekly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=5 AND GeoUnitMaster.GeoUnitID=@parentShaharID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsMandaliYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentShaharID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqMonthly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=5 AND GeoUnitMaster.GeoUnitID=@parentShaharID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
		AND ISNULL(GeoUnitMaster.IsSaaptaahikYukta,0)=0

	/* Mandal */
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsShaakhaaYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentMandalID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqDaily AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=4 AND GeoUnitMaster.GeoUnitID=@parentMandalID
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsSaaptaahikYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentMandalID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqWeekly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=4 AND GeoUnitMaster.GeoUnitID=@parentMandalID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsMandaliYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentMandalID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqMonthly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=4 AND GeoUnitMaster.GeoUnitID=@parentMandalID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
		AND ISNULL(GeoUnitMaster.IsSaaptaahikYukta,0)=0

	/* Graam */
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsShaakhaaYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentGraamID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqDaily AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=3 AND GeoUnitMaster.GeoUnitID=@parentGraamID
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsSaaptaahikYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentGraamID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqWeekly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=3 AND GeoUnitMaster.GeoUnitID=@parentGraamID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsMandaliYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentGraamID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqMonthly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=3 AND GeoUnitMaster.GeoUnitID=@parentGraamID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
		AND ISNULL(GeoUnitMaster.IsSaaptaahikYukta,0)=0

	/* Vasti */
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsShaakhaaYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentVastiID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqDaily AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=2 AND GeoUnitMaster.GeoUnitID=@parentVastiID
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsSaaptaahikYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentVastiID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqWeekly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=2 AND GeoUnitMaster.GeoUnitID=@parentVastiID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
	UPDATE GeoUnitMaster SET 
		GeoUnitMaster.IsMandaliYukta=(CASE WHEN EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK)
			INNER JOIN GeoUnitMaster G1 WITH(NOLOCK) ON G1.GeoUnitID=ShaakhaaMaster.GeoUnitID AND G1.ParentVastiID=GeoUnitMaster.GeoUnitID
			WHERE ShaakhaaMaster.FrequencyID=@freqMonthly AND ShaakhaaMaster.IsActive=1 AND ShaakhaaMaster.IsSankalpit=0)
			THEN 1 ELSE 0 END)
	FROM GeoUnitMaster
	WHERE GeoUnitMaster.LevelID=2 AND GeoUnitMaster.GeoUnitID=@parentVastiID AND ISNULL(GeoUnitMaster.IsShaakhaaYukta,0)=0
		AND ISNULL(GeoUnitMaster.IsSaaptaahikYukta,0)=0

--select * from GeoUnitMaster
--where GeoUnitMaster.GeoUnitID in (@parentNagarID, @parentShaharID, @parentMandalID, @parentGraamID, @parentVastiID)

	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH
END
GO

-------------------ManishShankar
ALTER PROCEDURE [dbo].[spGetSwayamsevaksListForGrid]
	@I_SwayamsevakName nvarchar(50)=null,
	@I_ParentBhaagID int=null,
	@I_ParentNagarID int=null,
	@I_ParentMandalID int=null,
	@I_ParentGraamID int=null,
	@I_ParentVastiID int=null,
	@I_IsActive bit=null,
	@I_PageNo int=1,
	@I_PageSize int=10000,
	@I_PraantID int=1
AS
BEGIN
	SET NOCOUNT ON;

	With CTE as
	(
	select 
SwayamsevakMaster.SwayamsevakID,
SwayamsevakMaster.FullName,
SwayamsevakMaster.MobileNumber,
SwayamsevakMaster.Email,
DaayitvaGeo.GeoUnitName +' '+LevelMaster.LevelName+' '+DaayitvaMaster.DaayitvaName as Daayitva
from SwayamsevakMaster with(nolock)
left outer join GeoUnitMaster as NiwasGeo with(nolock) on SwayamsevakMaster.LinkedGeoUnitID=NiwasGeo.GeoUnitID
left outer join SwayamsevakDaayitva with(nolock) on SwayamsevakMaster.SwayamsevakID=SwayamsevakDaayitva.SwayamsevakID
	AND SwayamsevakDaayitva.IsActive=1 AND SwayamsevakDaayitva.IsCurrent=1
left outer join LevelMaster with(nolock) on SwayamsevakDaayitva.LevelID=LevelMaster.LevelID
left outer join GeoUnitMaster as DaayitvaGeo with(nolock) on SwayamsevakDaayitva.DaayitvaGeoUnitID=DaayitvaGeo.GeoUnitID
left outer join DaayitvaMaster with(nolock) on SwayamsevakDaayitva.DaayitvaID=DaayitvaMaster.DaayitvaID
where SwayamsevakMaster.IsActive=1 
AND (SwayamsevakMaster.FullName LIKE CONCAT('%', @I_SwayamsevakName ,'%') 
		OR SwayamsevakMaster.MobileNumber LIKE CONCAT('%', @I_SwayamsevakName ,'%') 
		OR ISNULL(@I_SwayamsevakName,'')='')
	AND (NiwasGeo.ParentBhaagID = @I_ParentBhaagID OR @I_ParentBhaagID IS NULL)
		AND (NiwasGeo.ParentNagarID = @I_ParentNagarID OR @I_ParentNagarID IS NULL)
		AND (NiwasGeo.ParentMandalID = @I_ParentMandalID OR @I_ParentMandalID IS NULL)
		AND (NiwasGeo.ParentGraamID = @I_ParentGraamID OR @I_ParentGraamID IS NULL)
		AND (NiwasGeo.GeoUnitID = @I_ParentVastiID OR @I_ParentVastiID IS NULL)
		AND (NiwasGeo.IsActive=@I_IsActive OR @I_IsActive IS NULL)
		AND (NiwasGeo.PraantID=@I_PraantID OR @I_PraantID IS NULL)
),
CTECount As
(
select count(*) as TotalRows from CTE
)

select CTE.*,CTECount.TotalRows
from CTE
inner join CTECount on 1=1
order by FullName
offset (((@I_PageNo * @I_PageSize)- @I_PageSize)) ROWS
FETCH NEXT @I_PageSize ROWS ONLY
END
GO

--------spGetGatividhiMasterList--------

ALTER PROCEDURE [dbo].[spGetGatividhiMasterList]
	@I_PraantID INT=NULL,
	@I_IsActive BIT=NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    select * 
	from GatividhiMaster
	where (IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (PraantID=@I_PraantID OR @I_PraantID IS NULL)
END
GO

--------spGetAayaamMasterList--------

ALTER PROCEDURE [dbo].[spGetAayaamMasterList]
	@I_PraantID INT=NULL,
	@I_IsActive BIT=NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    select * 
	from AayaamMaster
	where (IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (PraantID=@I_PraantID OR @I_PraantID IS NULL)
END
GO

--------spGetSanghaPreritSansthaList--------

ALTER PROCEDURE [dbo].[spGetSanghaPreritSansthaList]
	@I_PraantID INT=NULL,
	@I_IsActive BIT=NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
		
    select * 
	from SanghaPreritSansthaa
	where (IsActive=@I_IsActive OR @I_IsActive IS NULL)
            AND (PraantID=@I_PraantID OR @I_PraantID IS NULL)
END
GO

--------spGetSwayamsevakDetailsForPortal--------

ALTER PROCEDURE [dbo].[spGetSwayamsevakDetailsForPortal]
	@iUserID INT
	,@iSwayamsevakID INT=NULL
AS
BEGIN
	
	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID FROM UserMaster WITH(NOLOCK) --@PrefLangID=PreferredLanguageID
	WHERE UserID=@iUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');

	SELECT DISTINCT 
		/* Basic INfo */
		SwayamsevakMaster.SwayamsevakID
		,SwayamsevakMaster.PraantID
		,SwayamsevakMaster.FullName
		,SwayamsevakMaster.MobileNumber
		,SwayamsevakMaster.Email
		,SwayamsevakMaster.LinkedGeoUnitID
		,(CASE WHEN @PrefLangID=@Marathi THEN LinkedGeo.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN LinkedGeo.GeoUnitNameHindi
			ELSE LinkedGeo.GeoUnitName END) AS LinkedGeoUnitName
		,LinkedGeo.ParentBhaagID as GeoUnitBhaagID
		,LinkedGeo.ParentNagarID as GeoUnitNagarID
		,LinkedGeo.ParentMandalID as GeoUnitMandalID
		,LinkedGeo.LevelID as GeoUnitLevelID
		,SwayamsevakMaster.LinkedShaakhaaID
		,(CASE WHEN @PrefLangID=@Marathi THEN LinkedShaakhaa.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN LinkedShaakhaa.GeoUnitNameHindi
			ELSE LinkedShaakhaa.GeoUnitName END) AS LinkedShaakhaaName
		,LinkedShaakhaa.ParentBhaagID as ShaakhaaBhaagID
		,LinkedShaakhaa.ParentNagarID as ShaakhaaNagarID
		,LinkedShaakhaa.ParentMandalID as ShaakhaaMandalID
		,LinkedShaakhaa.ParentGraamID as ShaakhaaGraamID
		,LinkedShaakhaa.ParentVastiID as ShaakhaaVastiID
		,SwayamsevakMaster.PreferredLanguageID
		,(CASE WHEN @PrefLangID=@Marathi THEN PrefLanguage.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN PrefLanguage.CodeForDisplayHindi
			ELSE PrefLanguage.CodeForDisplay END) AS PreferredLanguageCode
		,SwayamsevakMaster.CanUseApp

		/* Other Info */
		,SwayamsevakOtherInfo.SwayamsevakOtherInfoID
		,SwayamsevakOtherInfo.BloodGroupID
		,(CASE WHEN @PrefLangID=@Marathi THEN BloodGroup.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN BloodGroup.CodeForDisplayHindi
			ELSE BloodGroup.CodeForDisplay END) AS BloodGroupCode
		,SwayamsevakOtherInfo.MotherTongueID
		,SwayamsevakOtherInfo.MotherTongueCode
		,SwayamsevakOtherInfo.BirthDate
		,SwayamsevakOtherInfo.SanghaPraveshYear
		,SwayamsevakOtherInfo.FacebookUsage
		,SwayamsevakOtherInfo.TwitterUsage
		,SwayamsevakOtherInfo.InstagramUsage
		,SwayamsevakOtherInfo.KooUsage
		,SwayamsevakOtherInfo.IsPratidnyit
		,SwayamsevakOtherInfo.PratidnyaYear
		,SwayamsevakOtherInfo.IsGanaveshComplete
		,SwayamsevakOtherInfo.HasCap
		,SwayamsevakOtherInfo.HasShirt
		,SwayamsevakOtherInfo.HasPant
		,SwayamsevakOtherInfo.HasBelt
		,SwayamsevakOtherInfo.HasShoes
		,SwayamsevakOtherInfo.HasSocks
		,SwayamsevakOtherInfo.HasDanda

		,SwayamsevakOtherInfo.HasShaakhaaSanchaalanExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaExperience
		,SwayamsevakOtherInfo.ShaakhaaExperienceYearID
		,Experience.CodeForDisplay AS ShaakhaaExperienceYearCode
		,SwayamsevakOtherInfo.HasShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasBaalShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVidyaarthiShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasTarunVyavasaayeeShaakhaaOpeningExperience
		,SwayamsevakOtherInfo.HasProudhaVyavasaayeeShaakhaaOpeningExperience

		,SwayamsevakOtherInfo.Has2WVehicle
		,SwayamsevakOtherInfo.Has3WVehicle
		,SwayamsevakOtherInfo.Has4WVehicle
		,SwayamsevakOtherInfo.HasVehicleDriver
		,SwayamsevakOtherInfo.AreaOfInterestIDs
		,SwayamsevakOtherInfo.AreaOfExpertiseIDs
		,SwayamsevakOtherInfo.SecondaryMobileNumber
		,SwayamsevakOtherInfo.OfficePhoneNumber
		,SwayamsevakOtherInfo.HomePhoneNumber
		,SwayamsevakOtherInfo.WhatsAppNumber
		,SwayamsevakOtherInfo.SecondaryEmail
		,SwayamsevakOtherInfo.FacebookPage
		,SwayamsevakOtherInfo.TwitterHandle
		,SwayamsevakOtherInfo.InstagramHandle
		,SwayamsevakOtherInfo.KooHandle

		,SwayamsevakOtherInfo.MaxDaayitva
		,SwayamsevakOtherInfo.HasBeenVistaarak
		,SwayamsevakOtherInfo.HasBeenPrachaarak
		,SwayamsevakOtherInfo.VistaarakWeekCount
		,SwayamsevakOtherInfo.VistaarakMonthCount
		,SwayamsevakOtherInfo.VistaarakYearCount
		,SwayamsevakOtherInfo.PrachaarakYearCount

		/* Address */
		,AddressMaster.AddressID
		,AddressMaster.CurrentAddressLine1
		,AddressMaster.CurrentAddressLine2
		,AddressMaster.CurrentGraamName
		,AddressMaster.CurrentPostOffice
		,AddressMaster.CurrentDistrictID
		,(CASE WHEN @PrefLangID=@Marathi THEN CurrentDistrict.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN CurrentDistrict.DistrictNameHindi
			ELSE CurrentDistrict.DistrictName END) AS CurrentDistrictName
		,AddressMaster.CurrentPinCode
		,AddressMaster.CurrentStateID
		,(CASE WHEN @PrefLangID=@Marathi THEN CurrentState.StateNameMarathi
			WHEN @PrefLangID=@Hindi THEN CurrentState.StateNameHindi
			ELSE CurrentState.StateName END) AS CurrentStateName
		,AddressMaster.PermanentAddressLine1
		,AddressMaster.PermanentAddressLine2
		,AddressMaster.PermanentGraamName
		,AddressMaster.PermanentPostOffice
		,AddressMaster.PermanentDistrictID
		,(CASE WHEN @PrefLangID=@Marathi THEN PermanentDistrict.DistrictNameMarathi
			WHEN @PrefLangID=@Hindi THEN PermanentDistrict.DistrictNameHindi
			ELSE PermanentDistrict.DistrictName END) AS PermanentDistrictName
		,AddressMaster.PermanentPinCode
		,AddressMaster.PermanentStateID
		,(CASE WHEN @PrefLangID=@Marathi THEN PermanentState.StateNameMarathi
			WHEN @PrefLangID=@Hindi THEN PermanentState.StateNameHindi
			ELSE PermanentState.StateName END) AS PermanentStateName

		/* Sangha Shikshan */
		,SwayamsevakSanghaShikshan.SwayamsevakSanghaShikshanID
		,SwayamsevakSanghaShikshan.PraathamikYear
		,SwayamsevakSanghaShikshan.PrathamVarshaYear
		,SwayamsevakSanghaShikshan.DwitiyaVarshaYear
		,SwayamsevakSanghaShikshan.TrutiyaVarshaYear
		,SwayamsevakSanghaShikshan.YearsAsPraathamikShikshak
		,SwayamsevakSanghaShikshan.YearsAsPrathamVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsDwitiyaVarshaShikshak
		,SwayamsevakSanghaShikshan.YearsAsTrutiyaVarshaShikshak

		/* Occupation */
		,SwayamsevakOccupation.SwayamsevakOccupationID
		,SwayamsevakOccupation.OccupationCategoryID
		,OccupationCategory.CodeForDisplay AS OccupationCategoryCode
		,SwayamsevakOccupation.EducationUniversityID
		,SwayamsevakOccupation.EducationUniversityName
		,SwayamsevakOccupation.EducationInstitutionID
		,SwayamsevakOccupation.EducationInstitutionName
		,SwayamsevakOccupation.EducationProgramID
		,SwayamsevakOccupation.EducationProgramName
		/*,EducationProgram.CodeForDisplay AS EducationProgramName*/
		,SwayamsevakOccupation.EducationStandardID
		,SwayamsevakOccupation.EducationStandardName
		,SwayamsevakOccupation.EducationCourseID
		,SwayamsevakOccupation.EducationCourseName

		/*,EducationStandard.CodeForDisplay AS EducationStandardCode*/
		,SwayamsevakOccupation.EducationExpectedCompletionYear
		,SwayamsevakOccupation.SchoolJuniorCollegeName
		,SwayamsevakOccupation.JuniorCollegeProgramName
		,SwayamsevakOccupation.GovernmentDepartment
		,SwayamsevakOccupation.Designation
		,SwayamsevakOccupation.OfficeLocation
		,SwayamsevakOccupation.WeeklyOffDayIDs
		,SwayamsevakOccupation.WeeklyOffCycleID
		,SwayamsevakOccupation.IsShiftDuty
		,SwayamsevakOccupation.OfficeTimingFrom
		,SwayamsevakOccupation.OfficeTimingTo
		,SwayamsevakOccupation.IndustryVertical
		,SwayamsevakOccupation.OrganizationName
		,SwayamsevakOccupation.OrganizationAtRetirement
		,SwayamsevakOccupation.DesignationAtRetirement
		,SwayamsevakOccupation.DepartmentAtRetirement
		,SwayamsevakOccupation.Education

		/* Current Daayitva */
		,SwayamsevakDaayitva.SwayamsevakDaayitvaID
		,SwayamsevakDaayitva.DaayitvaID
		,(CASE WHEN @PrefLangID=@Marathi THEN DaayitvaMaster.DaayitvaNameMarathi
			WHEN @PrefLangID=@Hindi THEN DaayitvaMaster.DaayitvaNameHindi
			ELSE DaayitvaMaster.DaayitvaNameEnglish END) AS DaayitvaName
		,DaayitvaMaster.DaayitvaForID
		,SwayamsevakDaayitva.LevelID
		,(CASE WHEN @PrefLangID=@Marathi THEN LevelMaster.LevelMarathi
			WHEN @PrefLangID=@Hindi THEN LevelMaster.LevelHindi
			ELSE LevelMaster.LevelEnglish END) AS LevelName
		,SwayamsevakDaayitva.DaayitvaGeoUnitID
		,(CASE WHEN @PrefLangID=@Marathi THEN GeoUnitMaster.GeoUnitNameMarathi
			WHEN @PrefLangID=@Hindi THEN GeoUnitMaster.GeoUnitNameHindi
			ELSE GeoUnitMaster.GeoUnitName END) AS DaayitvaGeoUnitName
		,GeoUnitMaster.ParentBhaagID as DaayitvaBhaagID
		,GeoUnitMaster.ParentNagarID as DaayitvaNagarID
		,GeoUnitMaster.ParentMandalID as DaayitvaMandalID
		,GeoUnitMaster.ParentGraamID as DaayitvaGraamID
		,GeoUnitMaster.ParentVastiID as DaayitvaVastiID
		,SwayamsevakDaayitva.GatividhiID
		,(CASE WHEN @PrefLangID=@Marathi THEN GatividhiMaster.GatividhiNameMarathi
			WHEN @PrefLangID=@Hindi THEN GatividhiMaster.GatividhiNameHindi
			ELSE GatividhiMaster.GatividhiNameEnglish END) AS GatividhiName
		,SwayamsevakDaayitva.AayaamID
		,(CASE WHEN @PrefLangID=@Marathi THEN AayaamMaster.AayaamNameMarathi
			WHEN @PrefLangID=@Hindi THEN AayaamMaster.AayaamNameHindi
			ELSE AayaamMaster.AayaamNameEnglish END) AS AayaamName
		,SwayamsevakDaayitva.StartYear
		,SwayamsevakDaayitva.EndYear
		,SwayamsevakDaayitva.IsCurrent

	FROM SwayamsevakMaster WITH(NOLOCK)
	LEFT JOIN SwayamsevakOtherInfo WITH(NOLOCK) ON SwayamsevakOtherInfo.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakOtherInfo.IsActive=1
	LEFT JOIN AddressMaster WITH(NOLOCK) ON AddressMaster.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND AddressMaster.IsActive=1
	LEFT JOIN SwayamsevakSanghaShikshan WITH(NOLOCK) ON SwayamsevakSanghaShikshan.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakSanghaShikshan.IsActive=1
	LEFT JOIN SwayamsevakOccupation WITH(NOLOCK) ON SwayamsevakOccupation.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakOccupation.IsActive=1
	LEFT JOIN SwayamsevakDaayitva WITH(NOLOCK) ON SwayamsevakDaayitva.SwayamsevakID=SwayamsevakMaster.SwayamsevakID AND SwayamsevakDaayitva.IsCurrent=1
		AND SwayamsevakDaayitva.IsActive=1
	LEFT JOIN DaayitvaMaster WITH(NOLOCK) ON DaayitvaMaster.DaayitvaID=SwayamsevakDaayitva.DaayitvaID AND DaayitvaMaster.IsActive=1
	LEFT JOIN LevelMaster WITH(NOLOCK) ON LevelMaster.LevelID=SwayamsevakDaayitva.LevelID AND LevelMaster.IsActive=1
	LEFT JOIN GeoUnitMaster WITH(NOLOCK) ON GeoUnitMaster.GeoUnitID=SwayamsevakDaayitva.DaayitvaGeoUnitID
	LEFT JOIN GatividhiMaster WITH(NOLOCK) ON GatividhiMaster.GatividhiID=SwayamsevakDaayitva.GatividhiID AND GatividhiMaster.IsActive=1
	LEFT JOIN AayaamMaster WITH(NOLOCK) ON AayaamMaster.AayaamID=SwayamsevakDaayitva.AayaamID AND AayaamMaster.IsActive=1
	LEFT JOIN StateMaster CurrentState WITH(NOLOCK) ON CurrentState.StateID=AddressMaster.CurrentStateID AND CurrentState.IsActive=1
	LEFT JOIN StateMaster PermanentState WITH(NOLOCK) ON PermanentState.StateID=AddressMaster.PermanentStateID AND PermanentState.IsActive=1
	LEFT JOIN DistrictMaster CurrentDistrict WITH(NOLOCK) ON CurrentDistrict.DistrictID=AddressMaster.CurrentDistrictID AND CurrentDistrict.IsActive=1
	LEFT JOIN DistrictMaster PermanentDistrict WITH(NOLOCK) ON PermanentDistrict.DistrictID=AddressMaster.PermanentDistrictID AND PermanentDistrict.IsActive=1

	LEFT JOIN GeoUnitMaster LinkedGeo WITH(NOLOCK) ON LinkedGeo.GeoUnitID=SwayamsevakMaster.LinkedGeoUnitID
	LEFT JOIN GeoUnitMaster LinkedShaakhaa WITH(NOLOCK) ON LinkedShaakhaa.GeoUnitID=SwayamsevakMaster.LinkedShaakhaaID
	LEFT JOIN StaticMaster PrefLanguage WITH(NOLOCK) ON PrefLanguage.StaticID=SwayamsevakMaster.PreferredLanguageID
	LEFT JOIN StaticMaster BloodGroup WITH(NOLOCK) ON BloodGroup.StaticID=SwayamsevakOtherInfo.BloodGroupID
	LEFT JOIN StaticMaster Experience WITH(NOLOCK) ON Experience.StaticID=SwayamsevakOtherInfo.ShaakhaaExperienceYearID
	LEFT JOIN StaticMaster OccupationCategory WITH(NOLOCK) ON OccupationCategory.StaticID=SwayamsevakOccupation.OccupationCategoryID
	/*LEFT JOIN StaticMaster EducationStandard WITH(NOLOCK) ON EducationStandard.StaticID=SwayamsevakOccupation.EducationStandardID*/
	/*LEFT JOIN StaticMaster EducationProgram WITH(NOLOCK) ON EducationProgram.StaticID=SwayamsevakOccupation.EducationProgramID*/

	WHERE SwayamsevakMaster.SwayamsevakID=@iSwayamsevakID;
END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 05-01-2023
-- Description:	Getting Annual Baithak Shaakhaa Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAnnualBaithakShaakhaaVruttaForApp]
	@iAppUserID INT
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iBaithakTypeID INT=NULL
	,@iGeoUnitID INT=NULL
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT AnnualBaithakShaakhaaVrutta.AnnualBaithakShaakhaaVruttaID
		,GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName
		,@iBaithakTypeID AS AnnualBaithakTypeID
		,AnnualBaithakShaakhaaVrutta.ConductingDayCount
		,AnnualBaithakShaakhaaVrutta.BaalAverage
		,AnnualBaithakShaakhaaVrutta.TarunVidyaarthiAverage
		,AnnualBaithakShaakhaaVrutta.TarunVyavasaayeeAverage
		,AnnualBaithakShaakhaaVrutta.ProudhVyavasaayeeAverage
		,AnnualBaithakShaakhaaVrutta.VaarshikotsavMonth
		,AnnualBaithakShaakhaaVrutta.IsSewaVastiDefined
		,AnnualBaithakShaakhaaVrutta.SewaVastiSamparkCount
		,AnnualBaithakShaakhaaVrutta.IsSewaKaaryakartaaDefined
		,AnnualBaithakShaakhaaVrutta.SewaUpakramCount
		,AnnualBaithakShaakhaaVrutta.AnyaUpakramCount
		,AnnualBaithakShaakhaaVrutta.PraathamikCount
		,AnnualBaithakShaakhaaVrutta.PraathamikSakriyaCount
		,AnnualBaithakShaakhaaVrutta.PrathamGeneralCount
		,AnnualBaithakShaakhaaVrutta.PrathamGeneralSakriyaCount
		,AnnualBaithakShaakhaaVrutta.PrathamSpecialCount
		,AnnualBaithakShaakhaaVrutta.PrathamSpecialSakriyaCount
		,AnnualBaithakShaakhaaVrutta.DwitiyaGeneralCount
		,AnnualBaithakShaakhaaVrutta.DwitiyaGeneralSakriyaCount
		,AnnualBaithakShaakhaaVrutta.DwitiyaSpecialCount
		,AnnualBaithakShaakhaaVrutta.DwitiyaSpecialSakriyaCount
		,AnnualBaithakShaakhaaVrutta.TrutiyaGeneralCount
		,AnnualBaithakShaakhaaVrutta.TrutiyaGeneralSakriyaCount
		,AnnualBaithakShaakhaaVrutta.TrutiyaSpecialCount
		,AnnualBaithakShaakhaaVrutta.TrutiyaSpecialSakriyaCount
		,AnnualBaithakShaakhaaVrutta.IsShaakhaaToli
		,AnnualBaithakShaakhaaVrutta.IsShaakhaaPaalak
		,AnnualBaithakShaakhaaVrutta.IsActive
		,(CASE WHEN @PrefLangID=@Marathi THEN baithakType.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN baithakType.CodeForDisplayHindi
			ELSE baithakType.CodeForDisplay END) AS AnnualBaithakTypeCode
		,ShaakhaaMaster.FrequencyID
		,(CASE WHEN @PrefLangID=@Marathi THEN freq.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN freq.CodeForDisplayHindi
			ELSE freq.CodeForDisplay END) AS FrequencyCode
		,ShaakhaaMaster.VayogatID
		,(CASE WHEN @PrefLangID=@Marathi THEN vayogat.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN vayogat.CodeForDisplayHindi
			ELSE vayogat.CodeForDisplay END) AS VayogatCode
	FROM GeoUnitMaster WITH(NOLOCK)
	INNER JOIN ShaakhaaMaster WITH(NOLOCK) ON ShaakhaaMaster.GeoUnitID=GeoUnitMaster.GeoUnitID
		AND ShaakhaaMaster.IsActive=1 AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=0
	LEFT JOIN AnnualBaithakShaakhaaVrutta WITH(NOLOCK) ON 
		AnnualBaithakShaakhaaVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID
		AND AnnualBaithakShaakhaaVrutta.AnnualBaithakTypeID=@iBaithakTypeID
		AND AnnualBaithakShaakhaaVrutta.IsActive=1
	LEFT JOIN StaticMaster baithakType WITH(NOLOCK) ON baithakType.StaticID=@iBaithakTypeID
	LEFT JOIN StaticMaster freq WITH(NOLOCK) ON freq.StaticID=ShaakhaaMaster.FrequencyID
	LEFT JOIN StaticMaster vayogat WITH(NOLOCK) ON vayogat.StaticID=ShaakhaaMaster.VayogatID
	WHERE GeoUnitMaster.LevelID=1
		AND (GeoUnitMaster.ParentShaharID=@iShaharID 
			OR GeoUnitMaster.ParentNagarID=@iNagarID 
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID)
	ORDER BY GeoUnitMaster.DisplaySequence;

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 13-01-2023
-- Description:	Saving Annual Baithak Shaakhaa Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAnnualBaithakShaakhaaVruttaForApp]
	@iAppUserID INT
	,@iAnnualBaithakShaakhaaVruttaID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iAnnualBaithakTypeID INT=NULL
	,@iConductingDayCount INT=NULL
	,@iBaalAverage INT=NULL
	,@iTarunVidyaarthiAverage INT=NULL
	,@iTarunVyavasaayeeAverage INT=NULL
	,@iProudhVyavasaayeeAverage INT=NULL
	,@iVaarshikotsavMonth INT=NULL
	,@iIsSewaVastiDefined BIT=NULL
	,@iSewaVastiSamparkCount INT=NULL
	,@iIsSewaKaaryakartaaDefined BIT=NULL
	,@iSewaUpakramCount INT=NULL
	,@iAnyaUpakramCount INT=NULL
	,@iPraathamikCount INT=NULL
	,@iPraathamikSakriyaCount INT=NULL
	,@iPrathamGeneralCount INT=NULL
	,@iPrathamGeneralSakriyaCount INT=NULL
	,@iPrathamSpecialCount INT=NULL
	,@iPrathamSpecialSakriyaCount INT=NULL
	,@iDwitiyaGeneralCount INT=NULL
	,@iDwitiyaGeneralSakriyaCount INT=NULL
	,@iDwitiyaSpecialCount INT=NULL
	,@iDwitiyaSpecialSakriyaCount INT=NULL
	,@iTrutiyaGeneralCount INT=NULL
	,@iTrutiyaGeneralSakriyaCount INT=NULL
	,@iTrutiyaSpecialCount INT=NULL
	,@iTrutiyaSpecialSakriyaCount INT=NULL
	,@iIsShaakhaaToli BIT=NULL
	,@iIsShaakhaaPaalak BIT=NULL
	,@iModifiedBy INT
	,@oAbShaakhaaVruttaID INT OUTPUT
AS
BEGIN

	SET NOCOUNT ON;
	DECLARE @id INT=NULL, @iPraantID INT
	SET @id=(SELECT AnnualBaithakShaakhaaVruttaID FROM AnnualBaithakShaakhaaVrutta WITH(NOLOCK)
		WHERE GeoUnitID=@iGeoUnitID AND AnnualBaithakTypeID=@iAnnualBaithakTypeID);
	SET @iPraantID=(SELECT PraantID FROM GeoUnitMaster WITH(NOLOCK)
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
	BEGIN TRY	

	IF(@id IS NOT NULL) 
	BEGIN
		UPDATE AnnualBaithakShaakhaaVrutta SET
			ConductingDayCount=@iConductingDayCount
			,BaalAverage=@iBaalAverage
			,TarunVidyaarthiAverage=@iTarunVidyaarthiAverage
			,TarunVyavasaayeeAverage=@iTarunVyavasaayeeAverage
			,ProudhVyavasaayeeAverage=@iProudhVyavasaayeeAverage
			,VaarshikotsavMonth=@iVaarshikotsavMonth
			,IsSewaVastiDefined=@iIsSewaVastiDefined
			,SewaVastiSamparkCount=@iSewaVastiSamparkCount
			,IsSewaKaaryakartaaDefined=@iIsSewaKaaryakartaaDefined
			,SewaUpakramCount=@iSewaUpakramCount
			,AnyaUpakramCount=@iAnyaUpakramCount
			,PraathamikCount=@iPraathamikCount
			,PraathamikSakriyaCount=@iPraathamikSakriyaCount
			,PrathamGeneralCount=@iPrathamGeneralCount
			,PrathamGeneralSakriyaCount=@iPrathamGeneralSakriyaCount
			,PrathamSpecialCount=@iPrathamSpecialCount
			,PrathamSpecialSakriyaCount=@iPrathamSpecialSakriyaCount
			,DwitiyaGeneralCount=@iDwitiyaGeneralCount
			,DwitiyaGeneralSakriyaCount=@iDwitiyaGeneralSakriyaCount
			,DwitiyaSpecialCount=@iDwitiyaSpecialCount
			,DwitiyaSpecialSakriyaCount=@iDwitiyaSpecialSakriyaCount
			,TrutiyaGeneralCount=@iTrutiyaGeneralCount
			,TrutiyaGeneralSakriyaCount=@iTrutiyaGeneralSakriyaCount
			,TrutiyaSpecialCount=@iTrutiyaSpecialCount
			,TrutiyaSpecialSakriyaCount=@iTrutiyaSpecialSakriyaCount
			,IsShaakhaaToli=@iIsShaakhaaToli
			,IsShaakhaaPaalak=@iIsShaakhaaPaalak
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE AnnualBaithakShaakhaaVruttaID=@id;

		SET @oAbShaakhaaVruttaID=@id;
	END
	ELSE
	BEGIN

		INSERT INTO AnnualBaithakShaakhaaVrutta(
			PraantID
			,GeoUnitID
			,AnnualBaithakTypeID
			,ConductingDayCount
			,BaalAverage
			,TarunVidyaarthiAverage
			,TarunVyavasaayeeAverage
			,ProudhVyavasaayeeAverage
			,VaarshikotsavMonth
			,IsSewaVastiDefined
			,SewaVastiSamparkCount
			,IsSewaKaaryakartaaDefined
			,SewaUpakramCount
			,AnyaUpakramCount
			,PraathamikCount
			,PraathamikSakriyaCount
			,PrathamGeneralCount
			,PrathamGeneralSakriyaCount
			,PrathamSpecialCount
			,PrathamSpecialSakriyaCount
			,DwitiyaGeneralCount
			,DwitiyaGeneralSakriyaCount
			,DwitiyaSpecialCount
			,DwitiyaSpecialSakriyaCount
			,TrutiyaGeneralCount
			,TrutiyaGeneralSakriyaCount
			,TrutiyaSpecialCount
			,TrutiyaSpecialSakriyaCount
			,IsShaakhaaToli
			,IsShaakhaaPaalak
			,ModifiedDate
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iGeoUnitID
			,@iAnnualBaithakTypeID
			,@iConductingDayCount
			,@iBaalAverage
			,@iTarunVidyaarthiAverage
			,@iTarunVyavasaayeeAverage
			,@iProudhVyavasaayeeAverage
			,@iVaarshikotsavMonth
			,@iIsSewaVastiDefined
			,@iSewaVastiSamparkCount
			,@iIsSewaKaaryakartaaDefined
			,@iSewaUpakramCount
			,@iAnyaUpakramCount
			,@iPraathamikCount
			,@iPraathamikSakriyaCount
			,@iPrathamGeneralCount
			,@iPrathamGeneralSakriyaCount
			,@iPrathamSpecialCount
			,@iPrathamSpecialSakriyaCount
			,@iDwitiyaGeneralCount
			,@iDwitiyaGeneralSakriyaCount
			,@iDwitiyaSpecialCount
			,@iDwitiyaSpecialSakriyaCount
			,@iTrutiyaGeneralCount
			,@iTrutiyaGeneralSakriyaCount
			,@iTrutiyaSpecialCount
			,@iTrutiyaSpecialSakriyaCount
			,@iIsShaakhaaToli
			,@iIsShaakhaaPaalak
			,GETDATE()
			,@iModifiedBy            
		);
        
		SET @oAbShaakhaaVruttaID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 15-01-2023
-- Description:	Getting Annual Baithak Shaakhaa Viheen Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAnnualBaithakShaakhaaViheenVruttaForApp]
	@iAppUserID INT
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iBaithakTypeID INT=NULL
	,@iGeoUnitID INT=NULL
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT AnnualBaithakShaakhaaViheenVrutta.AnnualBaithakShaakhaaViheenVruttaID
		,@iBaithakTypeID AS AnnualBaithakTypeID
		,(CASE WHEN @PrefLangID=@Marathi THEN baithakType.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN baithakType.CodeForDisplayHindi
			ELSE baithakType.CodeForDisplay END) AS AnnualBaithakTypeCode
		,GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName

		,AnnualBaithakShaakhaaViheenVrutta.IsShaakhaaInPast
		,AnnualBaithakShaakhaaViheenVrutta.IsSaaptaahikInPast
		,AnnualBaithakShaakhaaViheenVrutta.IsMandaliInPast
		,AnnualBaithakShaakhaaViheenVrutta.PraathamikCount
		,AnnualBaithakShaakhaaViheenVrutta.PraathamikSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.PrathamGeneralCount
		,AnnualBaithakShaakhaaViheenVrutta.PrathamGeneralSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.PrathamSpecialCount
		,AnnualBaithakShaakhaaViheenVrutta.PrathamSpecialSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.DwitiyaGeneralCount
		,AnnualBaithakShaakhaaViheenVrutta.DwitiyaGeneralSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.DwitiyaSpecialCount
		,AnnualBaithakShaakhaaViheenVrutta.DwitiyaSpecialSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.TrutiyaGeneralCount
		,AnnualBaithakShaakhaaViheenVrutta.TrutiyaGeneralSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.TrutiyaSpecialCount
		,AnnualBaithakShaakhaaViheenVrutta.TrutiyaSpecialSakriyaCount
		,AnnualBaithakShaakhaaViheenVrutta.IsActive
	FROM GeoUnitMaster WITH(NOLOCK)
	LEFT JOIN AnnualBaithakShaakhaaViheenVrutta WITH(NOLOCK) ON 
		AnnualBaithakShaakhaaViheenVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID
		AND AnnualBaithakShaakhaaViheenVrutta.AnnualBaithakTypeID=@iBaithakTypeID
		AND AnnualBaithakShaakhaaViheenVrutta.IsActive=1
	LEFT JOIN StaticMaster baithakType WITH(NOLOCK) ON baithakType.StaticID=@iBaithakTypeID
	WHERE GeoUnitMaster.LevelID IN (2,3)
		AND NOT EXISTS(SELECT 1 FROM ShaakhaaMaster WITH(NOLOCK) 
			INNER JOIN GeoUnitMaster shaakhaa ON shaakhaa.GeoUnitID=ShaakhaaMaster.GeoUnitID
				AND (shaakhaa.ParentVastiID=GeoUnitMaster.GeoUnitID OR shaakhaa.ParentGraamID=GeoUnitMaster.GeoUnitID)
			WHERE ShaakhaaMaster.IsActive=1 AND ISNULL(ShaakhaaMaster.IsSankalpit,0)=0)
		AND (GeoUnitMaster.ParentShaharID=@iShaharID 
			OR GeoUnitMaster.ParentNagarID=@iNagarID 
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID)
	ORDER BY GeoUnitMaster.DisplaySequence;

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 15-01-2023
-- Description:	Saving Annual Baithak Shaakhaa Viheen Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAnnualBaithakShaakhaaViheenVruttaForApp]
	@iAppUserID INT
	,@iAnnualBaithakShaakhaaViheenVruttaID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iAnnualBaithakTypeID INT=NULL
	,@iIsShaakhaaInPast BIT=NULL
	,@iIsSaaptaahikInPast BIT=NULL
	,@iIsMandaliInPast BIT=NULL
	,@iPraathamikCount INT=NULL
	,@iPraathamikSakriyaCount INT=NULL
	,@iPrathamGeneralCount INT=NULL
	,@iPrathamGeneralSakriyaCount INT=NULL
	,@iPrathamSpecialCount INT=NULL
	,@iPrathamSpecialSakriyaCount INT=NULL
	,@iDwitiyaGeneralCount INT=NULL
	,@iDwitiyaGeneralSakriyaCount INT=NULL
	,@iDwitiyaSpecialCount INT=NULL
	,@iDwitiyaSpecialSakriyaCount INT=NULL
	,@iTrutiyaGeneralCount INT=NULL
	,@iTrutiyaGeneralSakriyaCount INT=NULL
	,@iTrutiyaSpecialCount INT=NULL
	,@iTrutiyaSpecialSakriyaCount INT=NULL
	,@iModifiedBy INT
	,@oAbShaakhaaViheenVruttaID INT OUTPUT
AS
BEGIN

	SET NOCOUNT ON;
	DECLARE @id INT=NULL, @iPraantID INT
	SET @id=(SELECT AnnualBaithakShaakhaaViheenVruttaID FROM AnnualBaithakShaakhaaViheenVrutta WITH(NOLOCK)
		WHERE GeoUnitID=@iGeoUnitID AND AnnualBaithakTypeID=@iAnnualBaithakTypeID);
	SET @iPraantID=(SELECT PraantID FROM GeoUnitMaster WITH(NOLOCK)
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
	BEGIN TRY	

	IF(@id IS NOT NULL) 
	BEGIN
		UPDATE AnnualBaithakShaakhaaViheenVrutta SET
			IsShaakhaaInPast=@iIsShaakhaaInPast
			,IsSaaptaahikInPast=@iIsSaaptaahikInPast
			,IsMandaliInPast=@iIsMandaliInPast
			,PraathamikCount=@iPraathamikCount
			,PraathamikSakriyaCount=@iPraathamikSakriyaCount
			,PrathamGeneralCount=@iPrathamGeneralCount
			,PrathamGeneralSakriyaCount=@iPrathamGeneralSakriyaCount
			,PrathamSpecialCount=@iPrathamSpecialCount
			,PrathamSpecialSakriyaCount=@iPrathamSpecialSakriyaCount
			,DwitiyaGeneralCount=@iDwitiyaGeneralCount
			,DwitiyaGeneralSakriyaCount=@iDwitiyaGeneralSakriyaCount
			,DwitiyaSpecialCount=@iDwitiyaSpecialCount
			,DwitiyaSpecialSakriyaCount=@iDwitiyaSpecialSakriyaCount
			,TrutiyaGeneralCount=@iTrutiyaGeneralCount
			,TrutiyaGeneralSakriyaCount=@iTrutiyaGeneralSakriyaCount
			,TrutiyaSpecialCount=@iTrutiyaSpecialCount
			,TrutiyaSpecialSakriyaCount=@iTrutiyaSpecialSakriyaCount
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE AnnualBaithakShaakhaaViheenVruttaID=@id;

		SET @oAbShaakhaaViheenVruttaID=@id;
	END
	ELSE
	BEGIN

		INSERT INTO AnnualBaithakShaakhaaViheenVrutta(
			PraantID
			,GeoUnitID
			,AnnualBaithakTypeID
			,IsShaakhaaInPast
			,IsSaaptaahikInPast
			,IsMandaliInPast
			,PraathamikCount
			,PraathamikSakriyaCount
			,PrathamGeneralCount
			,PrathamGeneralSakriyaCount
			,PrathamSpecialCount
			,PrathamSpecialSakriyaCount
			,DwitiyaGeneralCount
			,DwitiyaGeneralSakriyaCount
			,DwitiyaSpecialCount
			,DwitiyaSpecialSakriyaCount
			,TrutiyaGeneralCount
			,TrutiyaGeneralSakriyaCount
			,TrutiyaSpecialCount
			,TrutiyaSpecialSakriyaCount
			,ModifiedDate
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iGeoUnitID
			,@iAnnualBaithakTypeID
			,@iIsShaakhaaInPast
			,@iIsSaaptaahikInPast
			,@iIsMandaliInPast
			,@iPraathamikCount
			,@iPraathamikSakriyaCount
			,@iPrathamGeneralCount
			,@iPrathamGeneralSakriyaCount
			,@iPrathamSpecialCount
			,@iPrathamSpecialSakriyaCount
			,@iDwitiyaGeneralCount
			,@iDwitiyaGeneralSakriyaCount
			,@iDwitiyaSpecialCount
			,@iDwitiyaSpecialSakriyaCount
			,@iTrutiyaGeneralCount
			,@iTrutiyaGeneralSakriyaCount
			,@iTrutiyaSpecialCount
			,@iTrutiyaSpecialSakriyaCount
			,GETDATE()
			,@iModifiedBy            
		);
        
		SET @oAbShaakhaaViheenVruttaID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 16-01-2023
-- Description:	Getting Annual Baithak Mukhya Maarg Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAnnualBaithakMukhyaMaargVruttaForApp]
	@iAppUserID INT
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iBaithakTypeID INT=NULL
	,@iGeoUnitID INT=NULL
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT AnnualBaithakMukhyaMaargVrutta.AnnualBaithakMukhyaMaargVruttaID
		,@iBaithakTypeID AS AnnualBaithakTypeID
		,(CASE WHEN @PrefLangID=@Marathi THEN baithakType.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN baithakType.CodeForDisplayHindi
			ELSE baithakType.CodeForDisplay END) AS AnnualBaithakTypeCode
		,GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName
		,(CASE WHEN @PrefLangID=@Marathi THEN MukhyaMaargMaster.MukhyaMaargNameMarathi
			WHEN @PrefLangID=@Hindi THEN MukhyaMaargMaster.MukhyaMaargNameHindi
			ELSE MukhyaMaargMaster.MukhyaMaargName END) AS MukhyaMaargName

		,AnnualBaithakMukhyaMaargVrutta.ShaakhaaCount
		,AnnualBaithakMukhyaMaargVrutta.SaaptaahikCount
		,AnnualBaithakMukhyaMaargVrutta.MaasikCount
		,AnnualBaithakMukhyaMaargVrutta.GraamPramukhName
	FROM GeoUnitMaster WITH(NOLOCK)
	LEFT JOIN AnnualBaithakMukhyaMaargVrutta WITH(NOLOCK) ON 
		AnnualBaithakMukhyaMaargVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID
		AND AnnualBaithakMukhyaMaargVrutta.AnnualBaithakTypeID=@iBaithakTypeID
		AND AnnualBaithakMukhyaMaargVrutta.IsActive=1
	LEFT JOIN StaticMaster baithakType WITH(NOLOCK) ON baithakType.StaticID=@iBaithakTypeID
	LEFT JOIN MukhyaMaargMaster WITH(NOLOCK) ON MukhyaMaargMaster.MukhyaMaargID=GeoUnitMaster.MukhyaMaargID
	WHERE GeoUnitMaster.LevelID IN (3)
		AND GeoUnitMaster.MukhyaMaargID IS NOT NULL
		AND (GeoUnitMaster.ParentShaharID=@iShaharID 
			OR GeoUnitMaster.ParentNagarID=@iNagarID 
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID)
	ORDER BY GeoUnitMaster.DisplaySequence;

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 16-01-2023
-- Description:	Saving Annual Baithak Mukhya Maarg Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAnnualBaithakMukhyaMaargVruttaForApp]
	@iAppUserID INT
	,@iAnnualBaithakMukhyaMaargVruttaID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iAnnualBaithakTypeID INT=NULL
	,@iShaakhaaCount INT=NULL
	,@iSaaptaahikCount INT=NULL
	,@iMaasikCount INT=NULL
	,@iGraamPramukhName NVARCHAR(100)=NULL
	,@iModifiedBy INT
	,@oAbMukhyaMaargVruttaID INT OUTPUT
AS
BEGIN

	SET NOCOUNT ON;
	DECLARE @id INT=NULL, @iPraantID INT
	SET @id=(SELECT AnnualBaithakMukhyaMaargVruttaID FROM AnnualBaithakMukhyaMaargVrutta WITH(NOLOCK)
		WHERE GeoUnitID=@iGeoUnitID AND AnnualBaithakTypeID=@iAnnualBaithakTypeID);
	SET @iPraantID=(SELECT PraantID FROM GeoUnitMaster WITH(NOLOCK)
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
	BEGIN TRY	

	IF(@id IS NOT NULL) 
	BEGIN
		UPDATE AnnualBaithakMukhyaMaargVrutta SET
			ShaakhaaCount=@iShaakhaaCount
			,SaaptaahikCount=@iSaaptaahikCount
			,MaasikCount=@iMaasikCount
			,GraamPramukhName=@iGraamPramukhName
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE AnnualBaithakMukhyaMaargVruttaID=@id;

		SET @oAbMukhyaMaargVruttaID=@id;
	END
	ELSE
	BEGIN

		INSERT INTO AnnualBaithakMukhyaMaargVrutta(
			PraantID
			,GeoUnitID
			,AnnualBaithakTypeID
			,ShaakhaaCount
			,SaaptaahikCount
			,MaasikCount
			,GraamPramukhName
			,ModifiedDate
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iGeoUnitID
			,@iAnnualBaithakTypeID
			,@iShaakhaaCount
			,@iSaaptaahikCount
			,@iMaasikCount
			,@iGraamPramukhName
			,GETDATE()
			,@iModifiedBy            
		);
        
		SET @oAbMukhyaMaargVruttaID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 20-01-2023
-- Description:	Getting Annual Baithak Graam Vikas Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAnnualBaithakGraamVikasVruttaForApp]
	@iAppUserID INT
	,@iShaharID INT=NULL
	,@iNagarID INT=NULL
	,@iBaithakTypeID INT=NULL
	,@iGeoUnitID INT=NULL
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT AnnualBaithakGraamVikasVrutta.AnnualBaithakGraamVikasVruttaID
		,@iBaithakTypeID AS AnnualBaithakTypeID
		,(CASE WHEN @PrefLangID=@Marathi THEN baithakType.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN baithakType.CodeForDisplayHindi
			ELSE baithakType.CodeForDisplay END) AS AnnualBaithakTypeCode
		,GeoUnitMaster.GeoUnitID
		,CONCAT(mandal.GeoUnitName,'/',GeoUnitMaster.GeoUnitName) AS GeoUnitName

		,AnnualBaithakGraamVikasVrutta.IsUdayGraam
		,AnnualBaithakGraamVikasVrutta.IsPrabhaatGraam
	FROM GeoUnitMaster WITH(NOLOCK)
	INNER JOIN GeoUnitMaster mandal ON mandal.GeoUnitID=GeoUnitMaster.ParentMandalID
	LEFT JOIN AnnualBaithakGraamVikasVrutta WITH(NOLOCK) ON 
		AnnualBaithakGraamVikasVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID
		AND AnnualBaithakGraamVikasVrutta.AnnualBaithakTypeID=@iBaithakTypeID
		AND AnnualBaithakGraamVikasVrutta.IsActive=1
	LEFT JOIN StaticMaster baithakType WITH(NOLOCK) ON baithakType.StaticID=@iBaithakTypeID
	WHERE GeoUnitMaster.LevelID IN (3)
		AND ISNULL(GeoUnitMaster.IsForGraamVikas,0)=1
		AND (GeoUnitMaster.ParentShaharID=@iShaharID 
			OR GeoUnitMaster.ParentNagarID=@iNagarID 
			OR GeoUnitMaster.GeoUnitID=@iGeoUnitID)
	ORDER BY mandal.DisplaySequence,GeoUnitMaster.DisplaySequence;

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 20-01-2023
-- Description:	Saving Annual Baithak Graam Vikas Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAnnualBaithakGraamVikasVruttaForApp]
	@iAppUserID INT
	,@iAnnualBaithakGraamVikasVruttaID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iAnnualBaithakTypeID INT=NULL
	,@iIsUdayGraam BIT=NULL
	,@iIsPrabhaatGraam BIT=NULL
	,@iModifiedBy INT
	,@oAbGraamVikasVruttaID INT OUTPUT
AS
BEGIN

	SET NOCOUNT ON;
	DECLARE @id INT=NULL, @iPraantID INT
	SET @id=(SELECT AnnualBaithakGraamVikasVruttaID FROM AnnualBaithakGraamVikasVrutta WITH(NOLOCK)
		WHERE GeoUnitID=@iGeoUnitID AND AnnualBaithakTypeID=@iAnnualBaithakTypeID);
	SET @iPraantID=(SELECT PraantID FROM GeoUnitMaster WITH(NOLOCK)
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
	BEGIN TRY	

	IF(@id IS NOT NULL) 
	BEGIN
		UPDATE AnnualBaithakGraamVikasVrutta SET
			IsUdayGraam=@iIsUdayGraam
			,IsPrabhaatGraam=@iIsPrabhaatGraam
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE AnnualBaithakGraamVikasVruttaID=@id;

		SET @oAbGraamVikasVruttaID=@id;
	END
	ELSE
	BEGIN

		INSERT INTO AnnualBaithakGraamVikasVrutta(
			PraantID
			,GeoUnitID
			,AnnualBaithakTypeID
			,IsUdayGraam
			,IsPrabhaatGraam
			,ModifiedDate
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iGeoUnitID
			,@iAnnualBaithakTypeID
			,@iIsUdayGraam
			,@iIsPrabhaatGraam
			,GETDATE()
			,@iModifiedBy            
		);
        
		SET @oAbGraamVikasVruttaID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 26-01-2023
-- Description:	Getting Annual Baithak Nagar Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAnnualBaithakNagarVruttaForApp]
	@iAppUserID INT
	,@iNagarID INT=NULL
	,@iBaithakTypeID INT=NULL
AS
BEGIN

	SET NOCOUNT ON;

	--declare 	@iAppUserID INT=185	,@iNagarID INT=365,@iBaithakTypeID INT=233    --258,13849
	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT AnnualBaithakNagarVrutta.AnnualBaithakNagarVruttaID
		,@iBaithakTypeID AS AnnualBaithakTypeID
		,(CASE WHEN @PrefLangID=@Marathi THEN baithakType.CodeForDisplayMarathi
			WHEN @PrefLangID=@Hindi THEN baithakType.CodeForDisplayHindi
			ELSE baithakType.CodeForDisplay END) AS AnnualBaithakTypeCode
		,GeoUnitMaster.GeoUnitID
		,GeoUnitMaster.GeoUnitName

		,AnnualBaithakNagarVrutta.SewaVastiCount
		,AnnualBaithakNagarVrutta.ShaakhaaYuktaSewaVastiCount
		,AnnualBaithakNagarVrutta.SewaKaaryaYuktaSewaVastiCount
	FROM GeoUnitMaster WITH(NOLOCK)
	LEFT JOIN AnnualBaithakNagarVrutta WITH(NOLOCK) ON 
		AnnualBaithakNagarVrutta.GeoUnitID=GeoUnitMaster.GeoUnitID
		AND AnnualBaithakNagarVrutta.AnnualBaithakTypeID=@iBaithakTypeID
		AND AnnualBaithakNagarVrutta.IsActive=1
	LEFT JOIN StaticMaster baithakType WITH(NOLOCK) ON baithakType.StaticID=@iBaithakTypeID
	WHERE GeoUnitMaster.GeoUnitID=@iNagarID
		AND GeoUnitMaster.HasGraaminKshetra=0

END
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 26-01-2023
-- Description:	Saving Annual Baithak Nagar Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spSaveAnnualBaithakNagarVruttaForApp]
	@iAppUserID INT
	,@iAnnualBaithakNagarVruttaID INT=NULL
	,@iGeoUnitID INT=NULL
	,@iAnnualBaithakTypeID INT=NULL
	,@iSewaVastiCount INT=NULL
	,@iShaakhaaYuktaSewaVastiCount INT=NULL
	,@iSewaKaaryaYuktaSewaVastiCount INT=NULL
	,@iModifiedBy INT
	,@oAbNagarVruttaID INT OUTPUT
AS
BEGIN

	SET NOCOUNT ON;
	DECLARE @id INT=NULL, @iPraantID INT
	SET @id=(SELECT AnnualBaithakNagarVruttaID FROM AnnualBaithakNagarVrutta WITH(NOLOCK)
		WHERE GeoUnitID=@iGeoUnitID AND AnnualBaithakTypeID=@iAnnualBaithakTypeID);
	SET @iPraantID=(SELECT PraantID FROM GeoUnitMaster WITH(NOLOCK)
		WHERE GeoUnitMaster.GeoUnitID=@iGeoUnitID);
	BEGIN TRY	

	IF(@id IS NOT NULL) 
	BEGIN
		UPDATE AnnualBaithakNagarVrutta SET
			SewaVastiCount=@iSewaVastiCount
			,ShaakhaaYuktaSewaVastiCount=@iShaakhaaYuktaSewaVastiCount
			,SewaKaaryaYuktaSewaVastiCount=@iSewaKaaryaYuktaSewaVastiCount
			,ModifiedDate=GETDATE()
			,ModifiedBy=@iModifiedBy
		WHERE AnnualBaithakNagarVruttaID=@id;

		SET @oAbNagarVruttaID=@id;
	END
	ELSE
	BEGIN

		INSERT INTO AnnualBaithakNagarVrutta(
			PraantID
			,GeoUnitID
			,AnnualBaithakTypeID
			,SewaVastiCount
			,ShaakhaaYuktaSewaVastiCount
			,SewaKaaryaYuktaSewaVastiCount
			,ModifiedDate
			,ModifiedBy            
		)
		VALUES(@iPraantID
			,@iGeoUnitID
			,@iAnnualBaithakTypeID
			,@iSewaVastiCount
			,@iShaakhaaYuktaSewaVastiCount
			,@iSewaKaaryaYuktaSewaVastiCount
			,GETDATE()
			,@iModifiedBy            
		);
        
		SET @oAbNagarVruttaID=SCOPE_IDENTITY();
	END
	END TRY

	BEGIN CATCH
	IF @@TRANCOUNT>0
			ROLLBACK TRANSACTION;
		THROW
	END CATCH

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 26-01-2023
-- Description:	Getting Annual Baithak Ekatrit Vrutta for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetAnnualBaithakEkatritVruttaForApp]
	@iAppUserID INT
	,@iBaithakTypeID INT=NULL
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT 1 AS SambhagSam
		,0 AS VibhaagSam
		,SUM(CASE WHEN LevelID=7 AND IsMahaanagar=1 THEN 1 ELSE 0 END) AS JilhaSam
		,SUM(CASE WHEN LevelID=7 AND ParentMahaanagarID IS NOT NULL THEN 1 ELSE 0 END) AS BhaagCount
		,SUM(CASE WHEN LevelID=6 AND (ParentMahaanagarID IS NOT NULL OR IsMahaanagar=1) THEN 1 ELSE 0 END) AS NagarCount
		,SUM(CASE WHEN LevelID=2 AND (ParentMahaanagarID IS NOT NULL OR IsMahaanagar=1) THEN 1 ELSE 0 END) AS VastiCount
		,SUM(CASE WHEN LevelID=8 AND ParentMahaanagarID IS NULL THEN 1 ELSE 0 END) AS GraaminVibhaagCount
		,SUM(CASE WHEN LevelID=7 AND ParentMahaanagarID IS NULL AND ISNULL(IsMahaanagar,0)=0 THEN 1 ELSE 0 END) AS GraaminJilhaCount
		,SUM(CASE WHEN LevelID=6 AND ParentMahaanagarID IS NULL AND ISNULL(IsMahaanagar,0)=0 THEN 1 ELSE 0 END) AS GraaminTaalukaaCount
		,SUM(CASE WHEN LevelID=4 AND ParentMahaanagarID IS NULL AND ISNULL(IsMahaanagar,0)=0 THEN 1 ELSE 0 END) AS GraaminMandalCount
		,-3 AS GraaminNagarCount
		,SUM(CASE WHEN LevelID=2 AND ParentMahaanagarID IS NULL AND ISNULL(IsMahaanagar,0)=0 THEN 1 ELSE 0 END) AS GraaminVastiCount
	FROM GeoUnitMaster WITH(NOLOCK)
	WHERE GeoUnitMaster.PraantID=@PraantID
		AND GeoUnitMaster.IsActive=1

	SELECT -2 AS MahaanagarShaakhaaYuktaNagarCount
		,-2 AS MahaanagarSamparkYuktaNagarCount
		,-2 AS MahaanagarShaakhaaYuktaVastiCount
		,-2 AS MahaanagarSamparkYuktaVastiCount
		,-2 AS AnyaNagarShaakhaaYuktaNagarCount
		,-2 AS AnyaNagarSamparkYuktaNagarCount
		,-2 AS AnyaNagarMinTwoShaakhaaCount
		,-2 AS AnyaNagarShaakhaaYuktaVastiCount
		,-2 AS AnyaNagarSamparkYuktaVastiCount
		,-2 AS ShaakhaaYuktaJilhaCount
		,-2 AS MinFiveShaakhaaJilhaKendraCount
		,-2 AS ShaakhaaYuktaTaalukaaCount
		,-2 AS ShaakhaaYuktaTaalukaaKendraCount
		,-2 AS ShaakhaaYuktaMandalCount
		,-2 AS SaaptaahikYuktaMandalCount
		,-2 AS SamparkYuktaMandalCount
		,-2 AS SewaVastiCount
		,-2 AS ShaakhaaYuktaSewaVastiCount
		,-2 AS SewaKaaryaYuktaSewaVastiCount
		,-2 AS SewaVastiSamparkShaakhaaCount
		,-2 AS SewaUpakramShaakhaaCount
		,-2 AS AnyaUpakramShaakhaaCount
		,-2 AS TotalUpakramShaakhaaCount
		,-2 AS PraathamikPratinidhitShaakhaaCount
		,-2 AS PraathamikPratinidhitAnyaSthaanCount
		,-2 AS PraathamikPratinidhitTotalCount
		,-2 AS PoornaJilhaKendraCount
		,-2 AS PoornaJilhaCount
		,-2 AS PoornaTaalukaaCount
		,-2 AS JilhaWithPoornaTaalukaaCount
		,-2 AS TotalTaalukaaCountOfJilhaWithPoornaTaalukaa
		,-2 AS PoornaMandalCount
		,-2 AS TaalukaaWithPoornaMandalCount
		,-2 AS SankalpaPoornaJilhaKendraCount
		,-2 AS SankalpaPoornaJilhaCount
		,-2 AS SankalpaPoornaTaalukaaCount
		,-2 AS SankalpaJilhaWithPoornaTaalukaaCount
		,-2 AS SankalpaTotalTaalukaaCountOfJilhaWithPoornaTaalukaa
		,-2 AS SankalpaPoornaMandalCount
		,-2 AS SankalpaTaalukaaWithPoornaMandalCount
		,-2 AS MukhyaMaargCount
		,-2 AS MukhyaMaargGraamPramukhCount
		,-2 AS MukhyaMaargGraamCount
		,-2 AS MukhyaMaargShaakhaaYuktaGraamCount
		,-2 AS MukhyaMaargSaaptaahikYuktaGraamCount
		,-2 AS MukhyaMaargKaaryaViheenGraamWithGraamPramukhCount
		,-2 AS MukhyaMaargRemainingGraamCount
		,-2 AS MukhyaMaargPastShaakhaaGraamCount

		,-2 AS PrathamGeneralShikshaarthiCount
		,-2 AS PrathamGeneralSthaanCount
		,-2 AS PrathamGeneralTaalukaaCount
		,-2 AS DwitiyaGeneralShikshaarthiCount
		,-2 AS DwitiyaGeneralSthaanCount
		,-2 AS DwitiyaGeneralJilhaCount
		,-2 AS TrutiyaGeneralShikshaarthiCount
		,-2 AS TrutiyaGeneralSthaanCount
		,-2 AS TrutiyaGeneralVibhaagCount
		,-2 AS PrathamSpecialShikshaarthiCount
		,-2 AS PrathamSpecialSthaanCount
		,-2 AS BaalSahaakhaaCount
		,-2 AS TarunVidyaarthiShaakhaaCount
		,-2 AS TarunVyavasaayeeShaakhaaCount
		,-2 AS ProudhShaakhaaCount
		,-2 AS TotalShaakhaaCount
		,-2 AS SankalpaBaalSahaakhaaCount
		,-2 AS SankalpaTarunVidyaarthiShaakhaaCount
		,-2 AS SankalpaTarunVyavasaayeeShaakhaaCount
		,-2 AS SankalpaProudhShaakhaaCount
		,-2 AS SankalpaTotalShaakhaaCount
		,-2 AS BaalAverageShaakhaa
		,-2 AS TarunVidyaarthiAverageShaakhaa
		,-2 AS TarunVyavasaayeeAverageShaakhaa
		,-2 AS ProudhAverageShaakhaa
		,-2 AS TotalAverageShaakhaa
		,-2 AS ShishuAverageShaakhaa
		,-2 AS NagariyaBaalSaaptaahikCount
		,-2 AS NagariyaTarunVidyaarthiSaaptaahikCount
		,-2 AS NagariyaTarunVyavasaayeeSaaptaahikCount
		,-2 AS NagariyaProudhSaaptaahikCount
		,-2 AS NagariyaTotalSaaptaahikCount
		,-2 AS SankalpaNagariyaBaalSaaptaahikCount
		,-2 AS SankalpaNagariyaTarunVidyaarthiSaaptaahikCount
		,-2 AS SankalpaNagariyaTarunVyavasaayeeSaaptaahikCount
		,-2 AS SankalpaNagariyaProudhSaaptaahikCount
		,-2 AS SankalpaNagariyaTotalSaaptaahikCount
		,-2 AS GraaminBaalSaaptaahikCount
		,-2 AS GraaminTarunVidyaarthiSaaptaahikCount
		,-2 AS GraaminTarunVyavasaayeeSaaptaahikCount
		,-2 AS GraaminProudhSaaptaahikCount
		,-2 AS GraaminTotalSaaptaahikCount
		,-2 AS SankalpaGraaminBaalSaaptaahikCount
		,-2 AS SankalpaGraaminTarunVidyaarthiSaaptaahikCount
		,-2 AS SankalpaGraaminTarunVyavasaayeeSaaptaahikCount
		,-2 AS SankalpaGraaminProudhSaaptaahikCount
		,-2 AS SankalpaGraaminTotalSaaptaahikCount
		,-2 AS BaalAverageNagariyaSaaptaahik
		,-2 AS TarunVidyaarthiAverageNagariyaSaaptaahik
		,-2 AS TarunVyavasaayeeAverageNagariyaSaaptaahik
		,-2 AS ProudhAverageNagariyaSaaptaahik
		,-2 AS TotalAverageNagariyaSaaptaahik
		,-2 AS ShishuAverageNagariyaSaaptaahik
		,-2 AS BaalAverageGraaminSaaptaahik
		,-2 AS TarunVidyaarthiAverageGraaminSaaptaahik
		,-2 AS TarunVyavasaayeeAverageGraaminSaaptaahik
		,-2 AS ProudhAverageGraaminSaaptaahik
		,-2 AS TotalAverageGraaminSaaptaahik
		,-2 AS ShishuAverageGraaminSaaptaahik
		,-2 AS VidyaarthiMaasikCount
		,-2 AS VyavasaayeeMaasikCount
		,-2 AS TotalMaasikCount
		,-2 AS SankalpaVidyaarthiMaasikCount
		,-2 AS SankalpaVyavasaayeeMaasikCount
		,-2 AS SankalpaTotalMaasikCount
		,-2 AS BaalShaakhaaToliYuktaCount
		,-2 AS TarunVidyaarthiShaakhaaToliYuktaCount
		,-2 AS TarunVyavasaayeeShaakhaaToliYuktaCount
		,-2 AS ProudhShaakhaaToliYuktaCount
		,-2 AS TotalShaakhaaToliYuktaCount
		,-2 AS BaalShaakhaaPaalakYuktaCount
		,-2 AS VaarshikotsavCount
		,-2 AS SewaVastiIdentifiedShaakhaaCount
		,-2 AS SewaPramukhIdentifiedShaakhaaCount
		,-2 AS SewaUpakramCount
		,-2 AS SewaVastiSampark4Times
		,-2 AS SewaVastiSamparkThrice
		,-2 AS SewaVastiSamparkTwice
		,-2 AS SewaVastiSamparkOnes

END
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- ======================================================
-- Author:	Vinay Soman
-- Create date: 31-01-2023
-- Description:	Getting Help Video List for APP
-- ======================================================
ALTER PROCEDURE [dbo].[spGetHelpVideosForApp]
	@iAppUserID INT
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE @PraantID INT, @Marathi INT, @Hindi INT, @PrefLangID INT
	SELECT @PraantID=PraantID,@PrefLangID=PreferredLanguageID 
		FROM SwayamsevakMaster WITH(NOLOCK)
		WHERE SwayamsevakID=@iAppUserID;
	SET @Marathi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Marathi');
	SET @Hindi=(SELECT StaticID FROM StaticMaster WITH(NOLOCK) WHERE PraantID=@PraantID 
		AND EntityType='PreferredLanguage' AND Code='Hindi');
	IF @PrefLangID IS NULL
		SET @PrefLangID=@Marathi;

	SELECT HelpVideoMaster.HelpVideoID
		,(CASE WHEN @PrefLangID=@Marathi THEN HelpVideoMaster.ResourceLabelMarathi
			WHEN @PrefLangID=@Hindi THEN HelpVideoMaster.ResourceLabelHindi
			ELSE HelpVideoMaster.ResourceLabel END) AS ResourceLabel
		,(CASE WHEN @PrefLangID=@Marathi THEN HelpVideoMaster.ButtonLabelMarathi
			WHEN @PrefLangID=@Hindi THEN HelpVideoMaster.ButtonLabelHindi
			ELSE HelpVideoMaster.ButtonLabel END) AS ButtonLabel
		,HelpVideoMaster.ResourceLink
		,HelpVideoMaster.DisplaySequence
	FROM HelpVideoMaster WITH(NOLOCK)
	WHERE HelpVideoMaster.IsActive=1 AND HelpVideoMaster.PraantID=@PraantID
	ORDER BY HelpVideoMaster.DisplaySequence

END
GO

--insert into SwayamsevakTransfer(SwayamsevakID,SourceBhaagID,SourceLinkedGeoUnitID,DestinationBhaagID,StatusID,TransferInitiatedDate)
--values(71,91,10788,89,218,'2021-11-10')

