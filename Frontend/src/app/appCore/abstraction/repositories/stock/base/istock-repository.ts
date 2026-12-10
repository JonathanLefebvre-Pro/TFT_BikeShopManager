import { Observable } from "rxjs";
import { HttpResponse } from "@angular/common/http";

//Common endpoints of every stock controller : api/Stock/<Resource>/<Action>
export interface IStockRepository<TResponseDto, TAddDto, TUpdateDto = TAddDto> {
    get() : Observable<TResponseDto[]>;
    getById(id: number) : Observable<TResponseDto>;
    getByName(name: string) : Observable<TResponseDto[]>;
    add(obj: TAddDto) : Observable<number>;
    update(id: number, obj: TUpdateDto) : Observable<HttpResponse<boolean>>;
    delete(id: number) : Observable<HttpResponse<boolean>>;
}
