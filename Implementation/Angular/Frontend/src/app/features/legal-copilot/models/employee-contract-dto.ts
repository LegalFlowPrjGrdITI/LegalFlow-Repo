export interface DocumentImprovementResponseDTO {
  sections: DocumentSectionImprovementDTO[];
}

export interface DocumentSectionImprovementDTO {
  title: string;
  fields: SectionImprovementResultDTO[];
}

export interface SectionImprovementResultDTO {
  key: string;
  originalText: string;
  suggestedText: string;
  supportingChunks: string[];
}
//-------------------------------------------------------

export interface ImproveDocuemntSectionsRequestDTO {
  sections: Section[]
  filters: Filter[]
  topKPerSection: number
  categroyId:string
}

export interface Section {
  title: string
  fields: SectionData[]
}

export interface SectionData {
  key: string
  value: string
}

export interface Filter {
  key: string
  value: string
}
