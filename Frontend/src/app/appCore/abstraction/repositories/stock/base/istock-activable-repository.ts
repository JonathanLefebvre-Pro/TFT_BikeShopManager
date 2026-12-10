import { Observable } from "rxjs";
import { HttpResponse } from "@angular/common/http";

//Only for Article and BikeModel controllers : api/Stock/<Resource>/<Action>
export interface IStockActivableRepository {
    enable(id: number) : Observable<HttpResponse<boolean>>;
    disable(id: number) : Observable<HttpResponse<boolean>>;
}
