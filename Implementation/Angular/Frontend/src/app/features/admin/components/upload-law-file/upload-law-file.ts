import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminDocumentService } from '../../services/admin-document.service';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef } from '@angular/core';
import { ToastService } from '../../../../shared/ui/toast/toast.service';

@Component({
  selector: 'app-upload-law-file',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './upload-law-file.html',
  styleUrl: './upload-law-file.css'
})
export class UploadLawFile implements OnInit {

  private readonly _toast = inject(ToastService);

  categories:any[] = [];

  selectedCategoryId = '';

  selectedFile!: File;


  constructor(
    private adminDocumentService: AdminDocumentService,
  private cdr: ChangeDetectorRef
  ){}



  ngOnInit(): void {

    this.loadCategories();

  }



  loadCategories(){

  this.adminDocumentService.getCategories()
  .subscribe({

    next:(res)=>{

      this.categories = res.data;

      this.cdr.detectChanges();

    },

    error:(err)=>{

      console.log(err);

    }

  })

}



  onFileSelected(event:any){

    this.selectedFile = event.target.files[0];

  }



  upload(){

    const formData = new FormData();

    formData.append(
      'FormFile',
      this.selectedFile
    );

    formData.append(
      'CategoryId',
      this.selectedCategoryId
    );


    this.adminDocumentService.uploadLawFile(formData)
    .subscribe({

      next:(res:any)=>{
        this._toast.show("تم اضافة هذا الملف الي المرجع القانوي" ,'success')
      },

      error:(err:any)=>{
        this._toast.show("فشل في  اضافة هذا الملف الي المرجع القانوي" ,'error')
      }

    })

  }


}