// Body returned by the API on a business error :
// 409 {"code":"StockBrandError.AlreadyExists","message":"Brand already exists !"}
// 409 {"code":"StockCategoryError.InUse","message":"Category is used by 1 Categories !","errors":{"Categories":["1"]}}
// 422 {"code":"StockCategoryError.ValidationError","message":"…","errors":{"ParentCategoryId":["ParentCategory must belong to the same domain."]}}
export interface ApiErrorDto {
    code: string;
    message: string;
    errors?: Record<string, string[]>;
}
