import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminDocumentService } from '../../services/admin-document.service';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef } from '@angular/core';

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

        console.log(res);

      },

      error:(err:any)=>{

        console.log(err);

      }

    });

  }


}