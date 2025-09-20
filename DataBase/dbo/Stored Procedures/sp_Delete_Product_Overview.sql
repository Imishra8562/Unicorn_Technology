CREATE PROCEDURE [dbo].[sp_Delete_Product_Overview]
@Product_Overview_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Product_Overview SET Is_Active=0 WHERE Product_Overview_Id=@Product_Overview_Id
	SELECT @Product_Overview_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE PRODUCT OVERVIEW FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
