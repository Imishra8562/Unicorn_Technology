CREATE PROCEDURE [dbo].[sp_Delete_Product_Feature]
@Product_Feature_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	     UPDATE tbl_Product_Feature SET Is_Active=0 WHERE Product_Feature_Id=@Product_Feature_Id
	     SELECT @Product_Feature_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE PRODUCT FEATURE FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
