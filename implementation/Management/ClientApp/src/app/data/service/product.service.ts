import { Injectable } from '@angular/core';
import {ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Product} from "../model/product";
import {HttpParams} from "@angular/common/http";
import {Paging} from "../interface/Paging";
import {PagingResponse} from "../interface/PagingResponse";

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private apiService: ApiService) { }

  public all(): Observable<Product[]> {
    return this.apiService.get("/api/product");
  }

  public load(ID: string): Observable<Product> {
    return this.apiService.get("/product/" + ID);
  }

  public countAll(filter?: string): Observable<number> {
    if (filter) {
      const params = new HttpParams()
        .append("filter", filter);
      return this.apiService.get("/product/count", params);
    }
    return this.apiService.get("/product/count");
  }

  public loadPaged(paging: Paging): Observable<PagingResponse<Product>> {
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
    return this.apiService.put("/product/" + product.id, product);
  }

  public remove(product: Product): Observable<any> {
    return this.apiService.delete("/product/" + product.id);
  }
}
