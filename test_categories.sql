-- Test script to verify category data structure
SELECT 
    ServiceCategoryId,
    TenantId,
    Name,
    Description,
    ISNULL(ImageUrl, '') as ImageUrl,
    DisplayOrder,
    IsActive,
    Status,
    CreatedOn,
    CreatedBy,
    ModifiedOn,
    ModifiedBy
FROM ServiceCategories 
WHERE TenantId = 6 AND Status > 0 AND IsActive = 1
ORDER BY DisplayOrder, Name;