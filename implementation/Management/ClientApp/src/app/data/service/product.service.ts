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
    return this.apiService.get("/api/product", params);
  }

  public loadPaged(filter: string, sortOrder: string, pageNumber: number, pageSize: number) {
    const params = new HttpParams()
      .append("filter", filter)
      .append("sortOrder", sortOrder)
      .append("pageNumber", String(pageNumber))
      .append("pageSize", String(pageSize));

    return this.apiService.get("/api/product", params);
  }

  public create(product: Product): Observable<Product> {
    return this.apiService.post("/api/product", product);
  }

  public update(product: Product): Observable<Product> {
    const params = new HttpParams().append("id", product.id);
    return this.apiService.put("/api/product", product, params);
  }

  public remove(product: Product): Observable<any> {
    const params = new HttpParams().append("id", product.id);
    return this.apiService.delete("/api/product", params);
  }
}
