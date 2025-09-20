CREATE PROCEDURE [dbo].[sp_List_Tutorial_Video]
@Tutorial_Video_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Tutorial_Video_Id=0 SET @Tutorial_Video_Id=NULL
      SELECT * FROM tbl_Tutorial_Video WHERE Tutorial_Video_Id=ISNULL(@Tutorial_Video_Id,Tutorial_Video_Id) AND Is_Active=1 ORDER BY Tutorial_Video_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Tutorial Video FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END

