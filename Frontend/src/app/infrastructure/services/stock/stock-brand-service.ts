import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockBrandRepository } from "@appCore/abstraction/repositories/stock/istock-brand-repository";
import { StockBrandResponseDto } from "@appCore/dtos/stock/brands/stockBrandResponseDto";
import { StockBrandAddDto } from "@appCore/dtos/stock/brands/stockBrandAddDto";
import { StockBrandUpdateDto } from "@appCore/dtos/stock/brands/stockBrandUpdateDto";

@Service()
export class StockBrandService implements IStockBrandRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockBrandResponseDto[]> {
        const url: string = `/${"api/Stock/Brand/GetAsync"}`;
        return this.http.get<StockBrandResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockBrandResponseDto> {
        const url: string = `/${"api/Stock/Brand/GetByIdAsync"}/${id}`;
        return this.http.get<StockBrandResponseDto>(url);
    }

    public getByName(name: string): Observable<StockBrandResponseDto[]> {
        const url: string = `/${"api/Stock/Brand/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockBrandResponseDto[]>(url);
    }

    public add(obj: StockBrandAddDto): Observable<number> {
        const url: string = `/${"api/Stock/Brand/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockBrandUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Brand/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Brand/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }
}
