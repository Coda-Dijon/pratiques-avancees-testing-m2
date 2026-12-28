<template>
  <div class="slidev-layout cover w-full h-full relative">
    <div class="accent-corner" />
    <div class="titre">
      <slot />
    </div>
    <img src="/chasseur-du-bouchonnois.webp" alt="" class="chasseur" />
  </div>
</template>

<style scoped>
.accent-corner {
  position: absolute;
  top: 0;
  left: 5rem;
  width: 12%;
  height: 7%;
  background: var(--sv-yellow);
}

.titre {
  position: absolute;
  inset: 0 38% 0 5rem;
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  justify-content: center;
}

.titre :deep(p) {
  font-size: 1.3rem;
  line-height: 1.5;
}

.chasseur {
  position: absolute;
  right: 5rem;
  bottom: 0;
  height: 88%;
}
</style>
