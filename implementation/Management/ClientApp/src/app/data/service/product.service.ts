import { Injectable } from '@angular/core';
import {ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Product} from "../model/product";
import {HttpParams} from "@angular/common/http";
import {Paging} from "../interface/Paging";

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private apiService: ApiService) { }

  public all(): Observable<Product[]> {
    return this.apiService.get("/api/product");
  }

  public load(ID: string): Observable<Product> {
    const params = new HttpParams().append("id", ID);
    return this.apiService.get("/product", params);
  }

  public countAll(filter?: string): Observable<number> {
    if (filter) {
      const params = new HttpParams()
        .append("filter", filter);
      return this.apiService.get("/product/count", params);
    }
    return this.apiService.get("/product/count");
  }

  public loadPaged(paging: Paging): Observable<Product[]> {
    const params = new HttpParams()
      .append("Filter", paging.filter)
      .append("SortOrder", paging.sortOrder)
      .append("OrderBy", paging.sortBy)
      .append("PageNumber", String(paging.pageNumber))
      .append("PageSize", String(paging.pageSize));

    return this.apiService.get("/product/paged", params);
  }

  public create(product: Product): Observable<Product> {
    return this.apiService.post("/product", product);
  }

  public update(product: Product): Observable<Product> {
    const params = new HttpParams().append("id", product.id);
    return this.apiService.put("/product", product, params);
  }

  public remove(product: Product): Observable<any> {
    const params = new HttpParams().append("id", product.id);
    return this.apiService.delete("/product", params);
  }
}
