CREATE PROCEDURE [dbo].[sp_List_Product_Feature]
@Product_Feature_Id INT=NULL,
@Products_Id INT=NULL

AS
BEGIN    
BEGIN TRY   

    IF @Product_Feature_Id=0 SET @Product_Feature_Id=NULL
    IF @Products_Id=0 SET @Products_Id=NULL
	
    SELECT * FROM tbl_Product_Feature PF 
	INNER JOIN tbl_Products P ON PF.FK_Products_Id=P.Products_Id
	
	WHERE PF.Product_Feature_Id=ISNULL(@Product_Feature_Id,PF.Product_Feature_Id) AND
	PF.FK_Products_Id=ISNULL(@Products_Id,PF.FK_Products_Id) 

	AND PF.Is_Active=1 
	ORDER BY PF.Product_Feature_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST PRODUCT FEATURE FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
