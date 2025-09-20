CREATE PROCEDURE [dbo].[sp_List_Gallery]
@Gallery_Id INT=NULL,
@Portfolio_Id INT=Null
AS
BEGIN                           
 BEGIN TRY      

  IF @Gallery_Id=0 SET @Gallery_Id=NULL 
  IF @Portfolio_Id=0 Set @Portfolio_Id=NULL   
 select*from tbl_Gallery CD 
 LEFT JOIN tbl_Portfolio P ON CD.FK_Portfolio_Id = P.Portfolio_Id
 WHERE CD.Gallery_Id=ISNULL(@Gallery_Id,CD.Gallery_Id)
 AND CD.FK_Portfolio_Id=ISNULL(@Portfolio_Id,CD.FK_Portfolio_Id)
 AND CD.Is_Active=1 
 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Gallery FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END


