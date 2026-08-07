import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';


@Injectable({
  providedIn: 'root'
})
export class AdminDocumentService {


  constructor(
    private http: HttpClient
  ) { }



  getCategories() {

    return this.http.get<any>(
      `${environment.BACK_API_URL}DocumentCategory/get-all`
    );

  }



  uploadLawFile(formData: FormData) {

    return this.http.post<any>(
      `${environment.BACK_API_URL}Admin/upload-law-file`,
      formData
    );

  }


}