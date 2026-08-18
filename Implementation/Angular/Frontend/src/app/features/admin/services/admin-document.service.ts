import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class AdminDocumentService {
  constructor(private http: HttpClient) {}

  getCategories() {
    return this.http.get<any>(`${environment.BACK_API_URL}DocumentCategory/get-all`);
  }

  uploadLawFile(formData: FormData) {
    return this.http.post<any>(`${environment.BACK_API_URL}Admin/upload-law-file`, formData);
  }

  getLawFiles(page: number, pageSize: number, search: string) {
    let params = new HttpParams().set('PageNumber', page).set('PageSize', pageSize);

    if (search) {
      params = params.set('Search', search);
    }

    return this.http.get<any>(`${environment.BACK_API_URL}Admin/law-files`, { params });
  }

  deleteFile(id: string) {
    console.log(`${environment.BACK_API_URL}Document/delete/${id}/qdrant`);
    return this.http.delete<any>(`${environment.BACK_API_URL}Document/delete/${id}/qdrant`);
  }
}
