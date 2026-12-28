import { describe, expect, test } from 'vitest'
import { compter } from './texte'

describe('compter', () => {
  test.each([
    [0, '0 galinette'],
    [1, '1 galinette'],
    [2, '2 galinettes'],
    [-1, '-1 galinette'],
    [-2, '-2 galinettes'],
  ])('%i', (nombre, attendu) => {
    expect(compter(nombre, 'galinette')).toBe(attendu)
  })
})
