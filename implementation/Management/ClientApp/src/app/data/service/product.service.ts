import { Injectable } from '@angular/core';
import {ApiService} from "./api.service";
import {Observable, throwError} from "rxjs";
import {Product} from "../model/product";
import {HttpParams} from "@angular/common/http";
import {Paging} from "../interface/Paging";
import {PagingResponse} from "../interface/PagingResponse";
import {User} from "../model/user";

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private apiService: ApiService) { }

  public all(): Observable<Product[]> {
    return this.apiService.get("/product");
  }

  public load(ID: string): Observable<Product> {
    return this.apiService.get("/product/" + ID);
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

  public users(product: Product): Observable<User[]> {
    if (!product.id) {
      return throwError("id of product is null");
    }

    return this.apiService.get("/product/users/" + product.id);
  }

  public create(product: Product): Observable<Product> {
    return this.apiService.post("/product", product);
  }

  public update(product: Product): Observable<Product> {
    return this.apiService.put("/product/" + product.id, product);
  }

  public assignUsers(product: Product, users: User[]): Observable<Product> {
    if (product.id == null) {
      return throwError("id of product is null");
    }
    const userIds = users.map(u => u.id);
    return this.apiService.put("/product/users/" + product.id, userIds);
  }

  public remove(product: Product): Observable<any> {
    return this.apiService.delete("/product/" + product.id);
  }
}
