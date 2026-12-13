import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
export interface Producto { id:number; nombre:string; descripcion:string|null; precio:number; stock:number; }
export type ProductoEntrada=Omit<Producto,'id'>;
@Injectable({providedIn:'root'})
export class ProductoService {
 private http=inject(HttpClient); private url='/api/productos';
 listar():Observable<Producto[]>{return this.http.get<Producto[]>(this.url);}
 crear(data:ProductoEntrada):Observable<Producto>{return this.http.post<Producto>(this.url,data);}
 actualizar(id:number,data:ProductoEntrada):Observable<Producto>{return this.http.put<Producto>(`${this.url}/${id}`,data);}
 eliminar(id:number):Observable<void>{return this.http.delete<void>(`${this.url}/${id}`);}
}
