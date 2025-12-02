<script setup lang="ts">
import { ref } from 'vue';
import { Ckeditor  } from '@ckeditor/ckeditor5-vue';
import ClassicEditor from '@ckeditor/ckeditor5-build-classic';
import Button from 'primevue/button';
import ProgressBar from 'primevue/progressbar';
import Panel from 'primevue/panel';
import { compareTexts, type ComparisonResponse } from './services/ComparisonService';

const text1 = ref('');
const text2 = ref('');
const result = ref<ComparisonResponse | null>(null);
const loading = ref(false);

// Ckeditor  setup
const editor = ClassicEditor;
const editorConfig = {
  licenseKey: 'GPL', 
  toolbar: [
    'heading',
    '|',
    'bold',
    'italic',
    'link',
    'bulletedList',
    'numberedList',
    'blockQuote'
  ],
};


const handleCompare = async () => {
  loading.value = true;
  try {
    result.value = await compareTexts(text1.value, text2.value);
  } catch (error) {
    console.error("Error comparing texts:", error);
    alert("Failed to compare texts.");
  } finally {
    loading.value = false;
  }
};

const getPieceClass = (type: number) => {
  switch (type) {
    case 1: return 'text-deleted';   // Deleted (oldText)
    case 2: return 'text-inserted';  // Inserted (newText)
    case 3: return 'text-deleted';   // Imaginary (often treated as deleted)
    case 4: return 'text-modified';  // Modified
    default: return '';              // Unchanged
  }
};
</script>

<template>
  <div class="container mx-auto p-4">
    <h1 class="text-3xl font-bold mb-6 text-center">Text Comparison Tool</h1>

    <div class="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
      <div class="flex flex-col">
        <label class="font-semibold mb-2">Original Text</label>
        <!-- Use Ckeditor  (PascalCase) to match imported component -->
        <Ckeditor  :editor="editor" v-model="text1" :config="editorConfig" />
      </div>
      <div class="flex flex-col">
        <label class="font-semibold mb-2">Modified Text</label>
        <Ckeditor  :editor="editor" v-model="text2" :config="editorConfig" />
      </div>
    </div>

    <div class="flex justify-center mb-6">
      <Button
        label="Compare Texts"
        icon="pi pi-arrow-right-arrow-left"
        @click="handleCompare"
        :loading="loading"
      />
    </div>

    <div v-if="result" class="mb-6">
      <Panel header="Comparison Results">
        <div class="mb-4">
          <label class="font-semibold">
            Similarity Score: {{ result.similarityScore.toFixed(2) }}%
          </label>
          <ProgressBar :value="result.similarityScore" class="mt-2" />
        </div>

        <div
          class="grid grid-cols-1 md:grid-cols-2 gap-4 border p-4 rounded bg-gray-50 dark:bg-gray-800 overflow-x-auto"
        >
          <!-- Old Text View -->
          <div class="diff-pane">
            <h3 class="font-bold mb-2 text-center border-b pb-1">Original</h3>
            <div
              v-for="(line, i) in result.diff.oldText.lines"
              :key="'old-' + i"
              class="whitespace-pre-wrap font-mono text-sm"
            >
              <span
                v-for="(piece, j) in line.subPieces"
                :key="'old-p-' + j"
                :class="getPieceClass(piece.type)"
              >
                {{ piece.text }}
              </span>
            </div>
          </div>

          <!-- New Text View -->
          <div class="diff-pane">
            <h3 class="font-bold mb-2 text-center border-b pb-1">Modified</h3>
            <div
              v-for="(line, i) in result.diff.newText.lines"
              :key="'new-' + i"
              class="whitespace-pre-wrap font-mono text-sm"
            >
              <span
                v-for="(piece, j) in line.subPieces"
                :key="'new-p-' + j"
                :class="getPieceClass(piece.type)"
              >
                {{ piece.text }}
              </span>
            </div>
          </div>
        </div>
      </Panel>
    </div>
  </div>
</template>

<style>
.ck-editor__editable {
  min-height: 200px;
}

.text-deleted {
  background-color: #fecaca;
  text-decoration: line-through;
  color: #991b1b;
  padding: 2px 4px;
  border-radius: 3px;
}

.text-inserted {
  background-color: #bbf7d0;
  color: #166534;
  padding: 2px 4px;
  border-radius: 3px;
}

.text-modified {
  background-color: #fef08a;
  color: #854d0e;
  padding: 2px 4px;
  border-radius: 3px;
}

.dark .text-deleted {
  background-color: #7f1d1d;
  color: #fecaca;
}

.dark .text-inserted {
  background-color: #14532d;
  color: #bbf7d0;
}

.dark .text-modified {
  background-color: #713f12;
  color: #fef08a;
}

.diff-pane {
  font-family: 'Courier New', monospace;
  line-height: 1.6;
}
</style>
