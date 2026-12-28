export default {
  extends: ['@commitlint/config-conventional'],
  rules: {
    // « feat: Stryker chaque semaine » : les noms propres gardent leur majuscule
    'subject-case': [0],
    'body-max-line-length': [0],
  },
}
