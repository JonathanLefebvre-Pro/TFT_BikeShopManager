import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockArticleRepository } from "@appCore/abstraction/repositories/stock/istock-article-repository";
import { StockArticleResponseDto } from "@appCore/dtos/stock/articles/stockArticleResponseDto";
import { StockArticleAddDto } from "@appCore/dtos/stock/articles/stockArticleAddDto";
import { StockArticleUpdateDto } from "@appCore/dtos/stock/articles/stockArticleUpdateDto";

@Service()
export class StockArticleService implements IStockArticleRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockArticleResponseDto[]> {
        const url: string = `/${"api/Stock/Article/GetAsync"}`;
        return this.http.get<StockArticleResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockArticleResponseDto> {
        const url: string = `/${"api/Stock/Article/GetByIdAsync"}/${id}`;
        return this.http.get<StockArticleResponseDto>(url);
    }

    public getByName(name: string): Observable<StockArticleResponseDto[]> {
        const url: string = `/${"api/Stock/Article/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockArticleResponseDto[]>(url);
    }

    public add(obj: StockArticleAddDto): Observable<number> {
        const url: string = `/${"api/Stock/Article/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockArticleUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Article/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Article/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }

    public enable(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Article/EnableAsync"}/${id}`;
        return this.http.patch<boolean>(url, null, { observe: "response" });
    }

    public disable(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Article/DisableAsync"}/${id}`;
        return this.http.patch<boolean>(url, null, { observe: "response" });
    }
}
