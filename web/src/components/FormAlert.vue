<script setup lang="ts">
defineProps<{
    message?: string
}>()
</script>

<template>

<div
    v-if="message"
    class="rounded-md border border-destructive/50 bg-destructive/10 px-3 py-2 text-sm text-destructive"
>
    {{ message }}
</div>

</template>