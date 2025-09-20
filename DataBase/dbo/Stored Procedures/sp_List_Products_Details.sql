CREATE PROCEDURE [dbo].[sp_List_Products_Details]
@Products_Details_Id INT=NULL,
@Products_Id INT=NULL,
@Page_Link VARCHAR(100)=NULL
AS
BEGIN    
BEGIN TRY   

    IF @Products_Details_Id=0 SET @Products_Details_Id=NULL
    IF @Products_Id=0 SET @Products_Id=NULL
	IF @Page_Link IS NULL SET @Page_Link=NULL

    SELECT * FROM tbl_Products_Details MF 
	INNER JOIN tbl_Products ML ON MF.FK_Products_Id=ML.Products_Id

	WHERE MF.Products_Details_Id=ISNULL(@Products_Details_Id,MF.Products_Details_Id) 
	AND MF.FK_Products_Id=ISNULL(@Products_Id,MF.FK_Products_Id) 
	AND MF.Page_Link=ISNULL(@Page_Link,MF.Page_Link)

	AND MF.Is_Active=1 
	ORDER BY MF.Products_Details_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST PRODUCTS DETAILS FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END