CREATE PROCEDURE [dbo].[sp_List_Demo_Follow_Up]
@Demo_Follow_Up_Id INT=NULL,
@Customer_Demo_Id INT=NULL
AS
BEGIN                           
 BEGIN TRY      

      IF @Demo_Follow_Up_Id=0 SET @Demo_Follow_Up_Id=NULL 
      IF @Customer_Demo_Id=0 Set @Customer_Demo_Id=NULL
      
     select*from tbl_Demo_Follow_Up DF 
     INNER JOIN tbl_Customer_Demo CD ON DF.FK_Customer_Demo_Id = CD.Customer_Demo_Id     
     WHERE 
     DF.Demo_Follow_Up_Id=ISNULL(@Demo_Follow_Up_Id,DF.Demo_Follow_Up_Id)
     AND DF.FK_Customer_Demo_Id=ISNULL(@Customer_Demo_Id,DF.FK_Customer_Demo_Id)
     AND DF.Is_Active=1 ORDER BY Demo_Follow_Up_Id DESC

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Demo Follow Up FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END


