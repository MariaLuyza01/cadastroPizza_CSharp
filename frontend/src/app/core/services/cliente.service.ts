import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Cliente } from '../models/cliente';

@Injectable({
  providedIn: 'root'
})
export class ClienteService {

  private apiUrl = 'http://localhost:5157/Cliente';

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<Cliente[]>(this.apiUrl);
  }

  getById(id: number) {
    return this.http.get<Cliente>(`${this.apiUrl}/${id}`);
  }

  create(cliente: Cliente) {
    return this.http.post(this.apiUrl, cliente);
  }

  update(id: number, cliente: Cliente) {
    return this.http.put(`${this.apiUrl}/${id}`, cliente);
  }

  delete(id: number) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}