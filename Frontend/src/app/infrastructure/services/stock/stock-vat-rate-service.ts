import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockVatRateRepository } from "@appCore/abstraction/repositories/stock/istock-vat-rate-repository";
import { StockVatRateResponseDto } from "@appCore/dtos/stock/vat-rates/stockVatRateResponseDto";
import { StockVatRateAddDto } from "@appCore/dtos/stock/vat-rates/stockVatRateAddDto";
import { StockVatRateUpdateDto } from "@appCore/dtos/stock/vat-rates/stockVatRateUpdateDto";

@Service()
export class StockVatRateService implements IStockVatRateRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockVatRateResponseDto[]> {
        const url: string = `/${"api/Stock/VatRate/GetAsync"}`;
        return this.http.get<StockVatRateResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockVatRateResponseDto> {
        const url: string = `/${"api/Stock/VatRate/GetByIdAsync"}/${id}`;
        return this.http.get<StockVatRateResponseDto>(url);
    }

    public getByName(name: string): Observable<StockVatRateResponseDto[]> {
        const url: string = `/${"api/Stock/VatRate/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockVatRateResponseDto[]>(url);
    }

    public add(obj: StockVatRateAddDto): Observable<number> {
        const url: string = `/${"api/Stock/VatRate/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockVatRateUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/VatRate/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/VatRate/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }
}
