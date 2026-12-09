import { Observable } from "rxjs";
import { HttpResponse } from "@angular/common/http";

export interface IStockActivableRepository {
    disable(id: number) : Observable<HttpResponse<Object>>;
    enable(id: number) : Observable<HttpResponse<Object>>;
}
