// Body returned by the API on a business error, ex : 409 {"code":"StockBrandError.AlreadyExists","message":"Brand already exists !"}
export interface ApiErrorDto {
    code: string;
    message: string;
}
