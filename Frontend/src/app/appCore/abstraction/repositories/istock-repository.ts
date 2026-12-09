import { Observable } from "rxjs";
import { HttpResponse } from "@angular/common/http";

export interface IStockRepository<TResponseDto, TAddDto, TUpdateDto = TAddDto> {
    getById(id: number) : Observable<TResponseDto>;
    getByName(name: string) : Observable<TResponseDto[]>;
    get() : Observable<TResponseDto[]>;
    add(obj: TAddDto) : Observable<number>;
    delete(id: number) : Observable<HttpResponse<Object>>;
    update(id: number, obj: TUpdateDto) : Observable<HttpResponse<Object>>;
}
