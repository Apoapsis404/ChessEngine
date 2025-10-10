using System.Collections.ObjectModel;
using UnityEngine;

public class FenUtility {

    public const string StartPositionFEN = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

    public static PosInfo PositionFromFen(string fen) {
        PosInfo loadedPositionInfo = new(fen);
        return loadedPositionInfo;
    }


    public readonly struct PosInfo {
        public readonly string fen;
        public readonly ReadOnlyCollection<int> squares;

        public readonly bool whiteToMove;
        public readonly int moveCount;
        public readonly uint state;



        public PosInfo(string fen) {
            this.fen = fen;
            int[] squarePieces = new int[64];
            uint castling = 0;
            uint enPassant = 0;



            string[] sections = fen.Split(' ');

            int file = 0;
            int rank = 7;

            foreach (char c in sections[0]) {
                if (c == '/') {
                    file = 0;
                    rank--;
                    continue;
                }
                if (char.IsDigit(c)) {
                    file += (int)char.GetNumericValue(c);
                    continue;
                }
                int pieceColour = (char.IsUpper(c)) ? Piece.White : Piece.Black;
                int pieceType = char.ToLower(c) switch {
                    'k' => Piece.King,
                    'p' => Piece.Pawn,
                    'n' => Piece.Knight,
                    'b' => Piece.Bishop,
                    'r' => Piece.Rook,
                    'q' => Piece.Queen,
                    _ => Piece.None
                };

                squarePieces[rank * 8 + file] = pieceType | pieceColour;
                file++;
            }
            squares = new(squarePieces);
            whiteToMove = (sections[1] == "w");

            //Caslting rights
            foreach (char c in sections[2]) {
                switch (c) {
                    case 'K':
                        castling |= 0b1000;
                        break;
                    case 'Q':
                        castling |= 0b0100;
                        break;
                    case 'k':
                        castling |= 0b0010;
                        break;
                    case 'q':
                        castling |= 0b0001;
                        break;
                    default:
                        break;
                }
            }

            if (sections[3] != "-") {
                enPassant = Coordinate.FileFromSquareName(sections[4]);
            }
            uint halfMoveClock = uint.Parse(sections[4]);
            state = (enPassant << 4) | castling;
            state |= halfMoveClock << 16;
            moveCount = int.Parse(sections[5]);
        }
    }
}


