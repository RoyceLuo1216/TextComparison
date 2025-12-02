import axios from 'axios';

const API_URL = 'http://localhost:5244/api/compare'; // Adjust port as needed

export interface SubPiece {
    type: number; // 0: Unchanged, 1: Deleted (old), 2: Inserted (new), 3: Deleted, 4: Modified
    position: number;
    text: string;
    subPieces: SubPiece[];
}

export interface Line {
    type: number;
    position: number;
    text: string;
    subPieces: SubPiece[];
}

export interface TextDiff {
    lines: Line[];
    hasDifferences: boolean;
}

export interface ComparisonResponse {
    similarityScore: number;
    diff: {
        oldText: TextDiff;
        newText: TextDiff;
    };
}

export const compareTexts = async (text1: string, text2: string): Promise<ComparisonResponse> => {
    const response = await axios.post<ComparisonResponse>(API_URL, { text1, text2 });
    return response.data;
};
