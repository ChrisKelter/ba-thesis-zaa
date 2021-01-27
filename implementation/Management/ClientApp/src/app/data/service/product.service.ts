import { Injectable } from '@angular/core';
import {ApiService} from "./api.service";
import {Observable} from "rxjs";
import {Product} from "../model/product";
import {HttpParams} from "@angular/common/http";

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

  public loadPaged(pageNumber: number, pageSize: number, filter: string = "", sortOrder: string = "asc"): Observable<Product[]> {
    const params = new HttpParams()
      .append("Filter", filter)
      .append("SortOrder", sortOrder)
      .append("PageNumber", String(pageNumber))
      .append("PageSize", String(pageSize));

    return this.apiService.get("/product", params);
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
