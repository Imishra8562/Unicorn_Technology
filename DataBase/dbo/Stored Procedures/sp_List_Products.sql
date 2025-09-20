CREATE PROCEDURE [dbo].[sp_List_Products]
@Products_Id INT=NULL,
@Products_Code NVARCHAR(MAX)=NULL

AS   
SET NOCOUNT ON    
BEGIN    
 BEGIN TRY   
   BEGIN   

    IF @Products_Id=0 SET @Products_Id=NULL

    SELECT * FROM tbl_Products P
    WHERE P.Products_Id=ISNULL(@Products_Id,Products_Id) 
    AND P.Products_Code=ISNULL(@Products_Code,Products_Code)
    AND Is_Active=1 
    ORDER BY Products_Id
    
   END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST DPR Enquiry FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
