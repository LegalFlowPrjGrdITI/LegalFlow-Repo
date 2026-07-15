export interface DocumentPreviewModel {
    templateId: string;
    templateName: string;

    sections: PreviewSection[];
}

export interface PreviewSection {
    title: string;

    fields: PreviewField[];
}

export interface PreviewField {
    label: string;
    value: string;
}