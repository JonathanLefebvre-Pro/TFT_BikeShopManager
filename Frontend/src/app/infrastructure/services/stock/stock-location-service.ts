import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockLocationRepository } from "@appCore/abstraction/repositories/stock/istock-location-repository";
import { StockLocationResponseDto } from "@appCore/dtos/stock/locations/stockLocationResponseDto";
import { StockLocationAddDto } from "@appCore/dtos/stock/locations/stockLocationAddDto";
import { StockLocationUpdateDto } from "@appCore/dtos/stock/locations/stockLocationUpdateDto";

@Service()
export class StockLocationService implements IStockLocationRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockLocationResponseDto[]> {
        const url: string = `/${"api/Stock/Location/GetAsync"}`;
        return this.http.get<StockLocationResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockLocationResponseDto> {
        const url: string = `/${"api/Stock/Location/GetByIdAsync"}/${id}`;
        return this.http.get<StockLocationResponseDto>(url);
    }

    public getByName(name: string): Observable<StockLocationResponseDto[]> {
        const url: string = `/${"api/Stock/Location/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockLocationResponseDto[]>(url);
    }

    public add(obj: StockLocationAddDto): Observable<number> {
        const url: string = `/${"api/Stock/Location/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockLocationUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Location/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Location/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }
}
